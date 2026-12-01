/*
SelectChemicalCandidateUseCase continues the Compound Handbook chemical-analysis
workflow after the caller has selected one ChemicalEntity from a set of possible
resolution candidates.

This use case exists because chemical resolution can sometimes be ambiguous.

For example, the original chemical input may produce multiple possible
ChemicalEntity candidates.

Rather than restarting the entire analysis process, the caller can select one
candidate and provide its identifier to SelectChemicalCandidateUseCase.

The use case then:
1. retrieves the selected ChemicalEntity,
2. validates the entity,
3. classifies the entity,
4. generates its molecular formula when the entity is a Molecule,
5. calculates molar mass,
6. calculates elemental percent composition,
7. performs the requested chemical structure operations,
8. retrieves the requested experimental properties,
9. creates a successful resolution result for the selected entity,
10. returns the combined information inside AnalyzeChemicalResponse.

Unlike AnalyzeChemicalUseCase, this use case does not need to parse the original
chemical input again.

The caller has already selected the intended ChemicalEntity.

Therefore, this workflow begins with retrieval of that selected entity.
*/

/*
SelectChemicalCandidateUseCase implements ISelectChemicalCandidateUseCase.

The class uses constructor injection.

Each external collaborator required by the workflow is supplied through the
constructor and stored in a private readonly field.

This allows the use case to coordinate existing Compound Handbook services without
constructing those services itself.

The Execute method contains the main application workflow.
*/

using System.Collections.Generic;
using CompoundHandbook.Parsing;
using CompoundHandbook.Calculations;
using CompoundHandbook.Classification;
using CompoundHandbook.DataContracts;
using CompoundHandbook.Domain;
using CompoundHandbook.Resolution;
using CompoundHandbook.StructureGeneration;
using CompoundHandbook.Validation;

namespace CompoundHandbook.Application
{
    // SelectChemicalCandidateUseCase continues chemical analysis using a ChemicalEntity explicitly selected by the caller.
    public sealed class SelectChemicalCandidateUseCase : ISelectChemicalCandidateUseCase
    {
        // chemicalEntityRepository provides access to stored ChemicalEntity objects.
        private readonly IChemicalEntityRepository chemicalEntityRepository;

        // chemicalEntityValidator validates the selected ChemicalEntity before the remaining analysis operations are performed.
        private readonly IChemicalEntityValidator chemicalEntityValidator;

        // chemicalEntityClassifier determines the chemical classifications associated with the selected entity.
        private readonly IChemicalEntityClassifier chemicalEntityClassifier;

        // molecularFormulaGenerator generates a ChemicalFormula from a Molecule's MolecularGraph.
        private readonly IMolecularFormulaGenerator molecularFormulaGenerator;
        private readonly ChemicalFormulaParser formulaParser;

        // molarMassCalculator calculates the molar mass associated with a ChemicalFormula.
        private readonly IMolarMassCalculator molarMassCalculator;

        // percentCompositionCalculator calculates the elemental percent composition associated with a ChemicalFormula.
        private readonly IPercentCompositionCalculator percentCompositionCalculator;

        // structureGenerationService coordinates the requested chemical structure-generation operations.
        private readonly StructureGenerationService structureGenerationService;

        // chemicalPropertyService retrieves experimental chemical properties while using the Compound Handbook's configured caching behavior.
        private readonly CachedChemicalPropertyService chemicalPropertyService;

        /*
        The constructor receives every collaborator required by this use case.
        Each constructor parameter is assigned to the corresponding private readonly field.
        */
        public SelectChemicalCandidateUseCase(IChemicalEntityRepository chemicalEntityRepository, IChemicalEntityValidator chemicalEntityValidator,
        IChemicalEntityClassifier chemicalEntityClassifier, IMolecularFormulaGenerator molecularFormulaGenerator,
        IMolarMassCalculator molarMassCalculator, IPercentCompositionCalculator percentCompositionCalculator,
        StructureGenerationService structureGenerationService, CachedChemicalPropertyService chemicalPropertyService,
        ChemicalFormulaParser formulaParser)
        {
            this.chemicalEntityRepository = chemicalEntityRepository;
            this.chemicalEntityValidator = chemicalEntityValidator;
            this.chemicalEntityClassifier = chemicalEntityClassifier;
            this.molecularFormulaGenerator = molecularFormulaGenerator;
            this.formulaParser = formulaParser;
            this.molarMassCalculator = molarMassCalculator;
            this.percentCompositionCalculator = percentCompositionCalculator;
            this.structureGenerationService = structureGenerationService;
            this.chemicalPropertyService = chemicalPropertyService;
        }

        // Execute continues chemical analysis using the ChemicalEntity selected by the caller.
        public AnalyzeChemicalResponse Execute(SelectChemicalCandidateRequest request)
        {
            var entity = chemicalEntityRepository.FindById(request.CandidateEntityId)
                ?? throw new NotSupportedException("The selected chemical record is unavailable.");
            return AnalyzeEntity(entity, request);
        }

        public AnalyzeChemicalResponse ExecuteConfirmed(Molecule molecule, SelectChemicalCandidateRequest request)
        {
            return AnalyzeEntity(molecule, request);
        }

        private AnalyzeChemicalResponse AnalyzeEntity(ChemicalEntity entity, SelectChemicalCandidateRequest request)
        {
            List<string> messages = new();
            List<StructureGenerationResult> structures = new();
            var validation = chemicalEntityValidator.Validate(entity);
            if (!validation.IsValid)
            {
                throw new NotSupportedException("The selected chemical record is invalid.");
            }

            AddValidationMessages(validation, messages);
            var classification = chemicalEntityClassifier.Classify(entity);
            var formula = GetFormula(entity);



            // Calculate molar mass using the generated ChemicalFormula.
            CalculationResult molarMass = molarMassCalculator.Calculate(formula);

            // Calculate elemental percent composition.
            IReadOnlyCollection<ElementPercentComposition> percentComposition = percentCompositionCalculator.Calculate(formula);

            // A composition-only record has no graph to depict.
            if (entity is Molecule { Graph.Atoms.Count: 0 })
            {
                messages.Add("The catalog provides the formula but no molecular graph for structure rendering.");
            }

            // Perform every ChemicalOperation requested by the caller.
            foreach(ChemicalOperation operation in request.RequestedOperations)
            {
                if (entity is Molecule { Graph.Atoms.Count: 0 })
                {
                    structures.Add(new(StructureGenerationStatus.Unsupported, null, ["The catalog has no molecular graph for this record."]));
                    continue;
                }

                // Create one StructureGenerationRequest for the current operation
                StructureGenerationRequest structureRequest = new StructureGenerationRequest(entity, operation);

                // Execute the requested structure-generation operation.
                StructureGenerationResult structureResult = structureGenerationService.Generate(structureRequest);

                // Store the result so that it can later be included in the AnalyzeChemicalResponse.
                structures.Add(structureResult);
            }

            // Retrieve the experimental properties requested by the caller.
            PropertyRetrievalResult? properties = request.RequestedProperties.Count > 0
                ? RetrieveProperties(entity, request.RequestedProperties) : null;

            // Create a resolution result representing the entity as resolved.
            ChemicalEntityResolutionResult resolution = CreateResolutionResult(entity);

            // Combine the completed analysis results into one application-level response.
            return new AnalyzeChemicalResponse(resolution, classification, formula, molarMass, percentComposition, structures, properties, messages);
        }

        private ChemicalFormula GetFormula(ChemicalEntity entity)
        {
            if (entity is Molecule { Graph.Atoms.Count: > 0 } molecule)
            {
                return molecularFormulaGenerator.Generate(molecule.Graph);
            }

            var text = entity.Identifiers.FirstOrDefault(id => id.Type == ChemicalIdentifierType.Formula)?.Value;
            var parsed = text is null ? null : formulaParser.Parse(text);
            if (parsed is not { Success: true })
            {
                throw new NotSupportedException("The selected record has no supported formula.");
            }

            var kind = entity switch
            {
                Polymer => FormulaKind.RepeatUnit,
                Molecule => FormulaKind.Molecular,
                _ => FormulaKind.FormulaUnit
            };
            return new ChemicalFormula(parsed.Formula.OriginalText, kind, parsed.Formula.ElementCounts, parsed.Formula.Charge);
        }

        // RetrieveProperties creates the PropertyQuery required by the chemical property service.
        private PropertyRetrievalResult RetrieveProperties(ChemicalEntity entity, IReadOnlyCollection<ExperimentalPropertyKind> requestedProperties)
        {
            // Construct the property query that contains the ChemicalEntity and the requested property kinds
            PropertyQuery query = new PropertyQuery(entity, requestedProperties);

            // Delegate property retrieval to CachedChemicalPropertyService.
            return chemicalPropertyService.GetProperties(query);
        }

        /*
        CreateResolutionResult constructs the resolution result associated with the caller's explicit candidate selection.
        Since the caller has already selected the desired entity, the resolution status is Resolved.
        There are no remaining ambiguous candidates, so an empty candidate collection is supplied.
        There are also no additional resolution messages generated by this helper, so an empty string collection is supplied.
        */
        private static ChemicalEntityResolutionResult CreateResolutionResult(ChemicalEntity entity)
        {
            return new ChemicalEntityResolutionResult(ResolutionStatus.Resolved, entity, new List<ChemicalEntityCandidate>(), new List<string>());
        }

        /*
        AddValidationMessages copies each ValidationIssue message into the application-level message collection.
        static is appropriate because this helper does not access any instance fields belonging to SelectChemicalCandidateUseCase.
        */
        private static void AddValidationMessages(ValidationResult validationResult, ICollection<string> messages)
        {
            // Examine every ValidationIssue contained in the ValidationResult.
            foreach (ValidationIssue issue in validationResult.Issues)
            {
                // Add the human-readable validation message to the application's message collection.
                messages.Add(issue.Message);
            }
        }
    }
}