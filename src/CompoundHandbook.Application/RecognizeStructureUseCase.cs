/*
RecognizeStructureUseCase implements the application-level workflow for OCSR.
The user begins this workflow by supplying a StructureImageInput.
RecognizeStructureUseCase does not perform image recognition itself.
Instead, it delegates that responsibility to IOCSRProvider.

The workflow is:
StructureImageInput -> RecognizeStructureUseCase -> IOCSRProvider -> StructureRecognitionResult -(Success)-(Candidates)-(Messages)

If recognition succeeds, each StructureRecognitionCandidate can contain a
machine-readable representation of a possible recognized structure.

For the current architecture, the candidate's SMILES representation is converted
into a ChemicalIdentifier.

That identifier is then passed into the ordinary chemical-entity resolution
pipeline through IChemicalEntityResolver.

This is important architecturally because image-recognition workflow does not create an entirely 
separate system for finding ChemicalEntity objects.

image recognition -> recognized SMILES -> ChemicalIdentifier -> existing Resolution System

Therefore, the OCSR workflow reuses the same chemical-resolution infrastructure
already used elsewhere in Compound Handbook.
*/

/*
This class implements IRecognizeStructureUseCase. This class will provide a compatible
Execute method. The class receives two dependencies through its constructor
(IOCSRProvider and IChemicalEntityResolver). These dependencies are stored in private 
readonly fields. Therefore, they are only accessible inside this class, also
once the constructor assigns the dependency reference, the field cannot later be reassigned through normal instance code.

This is constructor dependency injection. The class therefore coordinates existing abstractions rather 
than constructing specific implementations internally.
*/

using CompoundHandbook.Domain;
using CompoundHandbook.Parsing;
using CompoundHandbook.Resolution;

namespace CompoundHandbook.Application 
{
    // RecognizeStructureUseCase coordinates OCSR and the existing chemical-entity resolution system.
    public sealed class RecognizeStructureUseCase(
    IOCSRProvider provider, IChemicalEntityResolver resolver) : IRecognizeStructureUseCase
    {
        public async Task<StructureRecognitionResult> ExecuteAsync(StructureImageInput input, CancellationToken cancellationToken)
        {
            var result = await provider.RecognizeAsync(input, cancellationToken);
            if (!result.Success) return result;
            {
                var candidates = result.Candidates.Select(candidate =>
                {
                    var identifier = string.IsNullOrEmpty(candidate.InChI) ? new ChemicalIdentifier(ChemicalIdentifierType.Smiles, candidate.Smiles) : new ChemicalIdentifier(ChemicalIdentifierType.InChI, candidate.InChI);
                    var resolution = resolver.Resolve(new(candidate.Smiles, ChemicalInputKind.StructureImage, null!, identifier));
                    return resolution.ResolvedEntity is Molecule molecule && molecule.Identifiers.Any(id => id.Type == ChemicalIdentifierType.Smiles && id.Value == candidate.Smiles) ? candidate with { Molecule = molecule, CatalogMatch = true } : candidate;
                }).ToArray();
                return new(true, candidates, result.Messages);
            }
        }
    }
}