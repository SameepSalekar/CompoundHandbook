
/*
AnalyzeChemicalUseCase coordinates the Compound Handbook chemical-analysis workflow.

The application separates formula-based analysis from compound-specific analysis.

A chemical formula can be parsed, validated, and used to calculate molar mass
and elemental percent composition without identifying a unique chemical entity.

For example, C2H6O can represent more than one compound. Consequently,
a molecular formula alone cannot establish a unique molecular structure.

The workflow is:

    Validate input
    Parse chemical formula
    Validate chemical formula
    Calculate molar mass
    Calculate elemental percent composition
    Attempt chemical entity resolution
    Validate and classify a resolved entity
    Generate supported molecular structures
    Retrieve requested experimental properties
    Assemble AnalyzeChemicalResponse

Failure to resolve a unique compound must not prevent valid formula-based
calculations from being returned to the web interface.
*/

using System;
using System.Collections.Generic;
using CompoundHandbook.Calculations;
using CompoundHandbook.Classification;
using CompoundHandbook.DataContracts;
using CompoundHandbook.Domain;
using CompoundHandbook.Parsing;
using CompoundHandbook.Resolution;
using CompoundHandbook.StructureGeneration;
using CompoundHandbook.Validation;

namespace CompoundHandbook.Application
{
    /*
    AnalyzeChemicalUseCase implements the application-level chemical-analysis
    workflow.

    It coordinates existing specialized services rather than reproducing
    their chemical algorithms.
    */
    public sealed class AnalyzeChemicalUseCase : IAnalyzeChemicalUseCase
    {
        // Parse textual chemical formulas.
        private readonly ChemicalFormulaParser chemicalFormulaParser;

        // Validate parsed chemical formulas.
        private readonly IChemicalFormulaValidator chemicalFormulaValidator;

        // Resolve chemical information to a chemical entity.
        private readonly IChemicalEntityResolver chemicalEntityResolver;

        // Validate resolved chemical entities.
        private readonly IChemicalEntityValidator chemicalEntityValidator;

        // Classify resolved chemical entities.
        private readonly IChemicalEntityClassifier chemicalEntityClassifier;

        // Preserve access to molecular formula generation.
        private readonly IMolecularFormulaGenerator molecularFormulaGenerator;

        // Calculate molar mass from chemical formulas.
        private readonly IMolarMassCalculator molarMassCalculator;

        // Calculate elemental percent composition.
        private readonly IPercentCompositionCalculator percentCompositionCalculator;

        // Coordinate molecular structure generation.
        private readonly StructureGenerationService structureGenerationService;

        // Retrieve experimental chemical properties.
        private readonly CachedChemicalPropertyService chemicalPropertyService;
        private readonly ISelectChemicalCandidateUseCase selectCandidate;

        /*
        Construct the chemical-analysis use case using dependency injection.

        The existing constructor dependencies are preserved so the
        application's dependency-injection configuration remains compatible.
        */
        public AnalyzeChemicalUseCase(ChemicalFormulaParser chemicalFormulaParser, IChemicalFormulaValidator chemicalFormulaValidator, IChemicalEntityResolver chemicalEntityResolver, IChemicalEntityValidator chemicalEntityValidator, IChemicalEntityClassifier chemicalEntityClassifier, IMolecularFormulaGenerator molecularFormulaGenerator, IMolarMassCalculator molarMassCalculator, IPercentCompositionCalculator percentCompositionCalculator, StructureGenerationService structureGenerationService, CachedChemicalPropertyService chemicalPropertyService, ISelectChemicalCandidateUseCase selectCandidate)
        {
            // Reject missing dependencies during construction.
            ArgumentNullException.ThrowIfNull(chemicalFormulaParser);
            ArgumentNullException.ThrowIfNull(chemicalFormulaValidator);
            ArgumentNullException.ThrowIfNull(chemicalEntityResolver);
            ArgumentNullException.ThrowIfNull(chemicalEntityValidator);
            ArgumentNullException.ThrowIfNull(chemicalEntityClassifier);
            ArgumentNullException.ThrowIfNull(molecularFormulaGenerator);
            ArgumentNullException.ThrowIfNull(molarMassCalculator);
            ArgumentNullException.ThrowIfNull(percentCompositionCalculator);
            ArgumentNullException.ThrowIfNull(structureGenerationService);
            ArgumentNullException.ThrowIfNull(chemicalPropertyService);

            // Store the dependencies supplied by the application.
            this.chemicalFormulaParser = chemicalFormulaParser;
            this.chemicalFormulaValidator = chemicalFormulaValidator;
            this.chemicalEntityResolver = chemicalEntityResolver;
            this.chemicalEntityValidator = chemicalEntityValidator;
            this.chemicalEntityClassifier = chemicalEntityClassifier;
            this.molecularFormulaGenerator = molecularFormulaGenerator;
            this.molarMassCalculator = molarMassCalculator;
            this.percentCompositionCalculator = percentCompositionCalculator;
            this.structureGenerationService = structureGenerationService;
            this.chemicalPropertyService = chemicalPropertyService;
            this.selectCandidate = selectCandidate;
        }

        /*
        Execute coordinates the complete chemical-analysis workflow.

        Formula-based calculations are performed before entity resolution.

        Compound-specific operations execute only when the resolver identifies
        a unique chemical entity.
        */
        public AnalyzeChemicalResponse Execute(AnalyzeChemicalRequest request)
        {
            // Verify that the caller supplied a request.
            ArgumentNullException.ThrowIfNull(request);

            // Collect diagnostic and validation messages.
            List<string> messages = new List<string>();

            // Collect molecular structure generation results.
            List<StructureGenerationResult> structures = new List<StructureGenerationResult>();

            // Reject empty chemical input.
            if (string.IsNullOrWhiteSpace(request.InputText))
            {
                throw new ArgumentException("Enter a chemical formula or identifier.");
            }

            var identifierType = request.InputKind switch
            {
                ChemicalInputKind.Name => ChemicalIdentifierType.CommonName,
                ChemicalInputKind.Smiles => ChemicalIdentifierType.Smiles,
                ChemicalInputKind.InChI => ChemicalIdentifierType.InChI,
                ChemicalInputKind.CatalogId => ChemicalIdentifierType.ExternalDatabaseId,
                _ => (ChemicalIdentifierType?)null
            };
            if (identifierType is { } type)
            {
                var identifier = new ChemicalIdentifier(type, request.InputText);
                var match = chemicalEntityResolver.Resolve(new(request.InputText, request.InputKind, null!, identifier));
                if (match.ResolvedEntity is { } entity)
                {
                    return selectCandidate.Execute(new(entity.Id, request.RequestedOperations, request.RequestedProperties));
                }

                return new AnalyzeChemicalResponse(match, null, null, null, [], [], null, match.Messages);
            }

            if (request.InputKind != ChemicalInputKind.Formula)
                throw new NotSupportedException("Choose a chemical formula or compound name.");

            // Parse the chemical formula entered by the user.
            FormulaParseResult parseResult = chemicalFormulaParser.Parse(request.InputText);

            // Reject chemical formulas that could not be parsed.
            if (!parseResult.Success || parseResult.Formula is null)
            {
                throw new ArgumentException(string.Join(" ", parseResult.Errors.Select(error => error.Message)));
            }

            // Preserve the successfully parsed chemical formula.
            ChemicalFormula formula = parseResult.Formula;

            // Validate the parsed chemical formula.
            ValidationResult formulaValidation = chemicalFormulaValidator.Validate(formula);

            // Collect diagnostic messages from formula validation.
            AddValidationMessages(formulaValidation, messages);

            // Stop processing when formula validation fails.
            if (!formulaValidation.IsValid)
            {
                throw new ArgumentException("The chemical formula is invalid: " + string.Join("; ", messages));
            }

            /*
            Calculate molar mass directly from the validated formula.

            This calculation does not require successful chemical entity
            resolution or a molecular structure.
            */
            CalculationResult molarMass = molarMassCalculator.Calculate(formula);

            /*
            Calculate elemental percent composition from the same formula.

            These calculations remain available even when the compound
            cannot be uniquely identified.
            */
            IReadOnlyCollection<ElementPercentComposition> percentComposition = percentCompositionCalculator.Calculate(formula);

            /*
            Construct a chemical entity resolution request.

            The resolver may return a resolved, ambiguous, or unsuccessful
            result without invalidating the formula-based calculations.
            */
            ChemicalResolutionRequest resolutionRequest = new ChemicalResolutionRequest(request.InputText, request.InputKind, formula, null!);

            // Attempt to identify a unique chemical entity.
            ChemicalEntityResolutionResult resolution = chemicalEntityResolver.Resolve(resolutionRequest);

            /*
            Initialize optional compound-specific results.

            These values remain unavailable when the formula cannot be
            associated with a unique chemical entity.

            The existing response constructor accepts these arguments.
            Its nullable annotations should eventually reflect that
            classification and property results may be absent.
            */
            ChemicalClassificationResult classification = null!;
            PropertyRetrievalResult properties = null!;

            // Continue with compound-specific analysis only when a unique chemical entity has been identified.
            if (resolution.Status == ResolutionStatus.Resolved && resolution.ResolvedEntity is not null)
            {
                // Obtain the resolved chemical entity.
                ChemicalEntity entity = resolution.ResolvedEntity;

                if (entity is not Molecule || entity is Molecule { Graph.Atoms.Count: 0 })
                {
                    return selectCandidate.Execute(new(entity.Id, request.RequestedOperations, request.RequestedProperties));
                }

                // Validate the resolved entity.
                ValidationResult entityValidation = chemicalEntityValidator.Validate(entity);

                // Collect entity-validation diagnostic messages.
                AddValidationMessages(entityValidation, messages);

                /*
                Classify the chemical entity.

                Classification is based on the resolved entity rather
                than an unsupported assumption about its molecular structure.
                */
                if (!entityValidation.IsValid)
                    return new AnalyzeChemicalResponse(resolution, null, formula, molarMass, percentComposition, structures, null, messages);

                classification = chemicalEntityClassifier.Classify(entity);

                /*
                Preserve the original parsed formula.

                A formula generated from an incomplete molecular graph
                must not replace the validated input formula.
                */

                // Execute each requested structure-generation operation.
                foreach (ChemicalOperation operation in request.RequestedOperations)
                {
                    // Construct the structure-generation request.
                    StructureGenerationRequest structureRequest = new StructureGenerationRequest(entity, operation);

                    // Execute the selected structure-generation operation.
                    StructureGenerationResult structureResult = structureGenerationService.Generate(structureRequest);

                    // Store the resulting structure information.
                    structures.Add(structureResult);
                }

                /*
                Retrieve experimental properties only when requested.

                An empty requested-property collection should not
                trigger an unnecessary property retrieval.
                */
                if (request.RequestedProperties.Count > 0)
                {
                    // Construct the experimental property query.
                    PropertyQuery propertyQuery = new PropertyQuery(entity, request.RequestedProperties);

                    // Retrieve properties using the configured property service.
                    properties = chemicalPropertyService.GetProperties(propertyQuery);
                }
            }
            else
            {
                /*
                Explain why compound-specific results are unavailable.

                Formula calculations remain valid despite unsuccessful
                chemical entity resolution.
                */
                messages.Add("No unique compound record was identified. Formula-based calculations are available. Structure generation, classification, and experimental properties require a verified chemical entity.");
            }

            /*
            Assemble the complete chemical-analysis response.

            The response contains the resolution result, optional
            compound-specific information, formula calculations,
            structure results, and diagnostic messages.
            */
            return new AnalyzeChemicalResponse(resolution, classification, formula, molarMass, percentComposition, structures, properties, messages);
        }


        // Copy validation issue messages into the application-level diagnostic message collection.
        private static void AddValidationMessages(ValidationResult validationResult, ICollection<string> messages)
        {
            // Copy each human-readable validation message.
            foreach (ValidationIssue issue in validationResult.Issues)
            {
                messages.Add(issue.Message);
            }
        }
    }
}