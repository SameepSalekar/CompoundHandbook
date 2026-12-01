/*
StructureRecognitionCandidate represents one possible chemical structure identified
by an Optical Chemical Structure Recognition (OCSR) provider.

An image-recognition system may not always determine one chemical structure with
absolute certainty.

Instead, the recognition provider may identify one or more possible structures.

Each possible structure can therefore be represented as a
StructureRecognitionCandidate.

StructureRecognitionCandidate will contain 3 pieces of information:
(i)   Confidence: A numerical value describing the confidence associated with the recognized candidate.
(ii)  Smiles: The SMILES representation of the recognized chemical structure.
(iii) InChI: The InChI representation of the recognized chemical structure.

StructureRecognitionCandidate does not itself determine whether the candidate is correct.
It simply stores the information returned by the OCSR recognition process.
*/

/*
StructureRecognitionCandidate is declared as a sealed class.
The sealed keyword prevents another class from inheriting from this class.
The class will contain 3 read-only properties.
*/

using CompoundHandbook.Domain;

namespace CompoundHandbook.Application
{
    // StructureRecognitionCandidate represents one possible chemical structure by an OCSR operation
    public sealed record StructureRecognitionCandidate(Molecule Molecule, string Formula, string Smiles, string InChI, bool CatalogMatch = false);
}