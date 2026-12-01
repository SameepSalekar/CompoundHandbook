/*
The Compound Handbook is designed to store and represent different types of chemical
entities.

However, not all chemical substances can be represented using the same structural
or computational approach.

For example, a discrete molecule can be represented using a MolecularGraph containing
atoms and the bonds connecting those atoms.

An ionic solid, on the other hand, requires information about the arrangement of ions
throughout an extended crystal lattice.

Similarly, polymers, metallic materials, network covalent solids, and proteins may
require different types of structural and chemical information.

The Compound Handbook therefore needs a way to identify the category to which a
particular chemical entity record inside its catalog belongs.

This is why CatalogEntityKind is being created.

CatalogEntityKind allows the Compound Handbook to identify the category of a chemical
entity without having to represent that category using an arbitrary string.
*/

/*
The following CatalogEntityKind is an enumeration.

An enumeration is a value type that defines a fixed set of named constants.

I do not want the different categories of chemical entities inside the catalog to be
represented using arbitrary strings. Instead, I want the Compound Handbook to use
predefined values for these categories.

CatalogEntityKind is therefore being created as its own datatype.

A variable or property whose datatype is CatalogEntityKind can use one of the named
values defined inside this enumeration.

The following six chemical entity categories are being defined:

(i)   Molecule
(ii)  IonicSolid
(iii) NetworkCovalentSolid
(iv)  Metal
(v)   Polymer
(vi)  Protein

These categories are intended to distinguish between the different types of chemical
entities that the Compound Handbook may need to handle.

However, these categories are not necessarily mutually exclusive from a chemical
perspective.

For example, a protein is both a macromolecule and a biological polymer.

The Protein value is being defined separately so that the Compound Handbook can
distinguish proteins from other molecular and polymeric entities whenever
protein-specific information or computational operations are required.
*/

// The following file-scoped namespace applies to the declarations throughout this file.
namespace CompoundHandbook.Domain;

public enum CatalogEntityKind
{
    /*
    Represents a discrete molecular entity.

    A molecule consists of a defined group of atoms that are chemically bonded
    together, primarily through covalent bonds.

    The structure of a molecule can be represented using a MolecularGraph,
    in which atoms are represented as vertices and bonds are represented as edges.

    Examples:
    (i)   Water (H2O)
    (ii)  Methane (CH4)
    (iii) Ethanol (C2H6O)
    */
    Molecule,

    /*
    Represents an ionic solid.

    An ionic solid consists of positively charged cations and negatively charged
    anions that are held together primarily through electrostatic attraction.

    These ions are arranged throughout an extended ionic lattice rather than
    necessarily forming separate discrete molecular units.

    Examples:
    (i)   Sodium Chloride (NaCl)
    (ii)  Magnesium Oxide (MgO)
    (iii) Calcium Fluoride (CaF2)
    */
    IonicSolid,

    /*
    Represents a network covalent solid.

    A network covalent solid consists of atoms that are connected through
    covalent bonds throughout an extended structural network.

    Unlike an ordinary molecular substance, a network covalent solid does not
    consist of separate discrete molecules.

    The covalently bonded network can extend in one, two, or three dimensions,
    depending upon the structure of the material.

    Examples:
    (i)   Diamond (C)
    (ii)  Quartz (SiO2)
    (iii) Silicon Carbide (SiC)
    */
    NetworkCovalentSolid,

    /*
    Represents a metal or a metallic material.

    Metallic bonding involves valence electrons that are delocalized throughout
    the metallic structure rather than being localized between particular
    pairs of atoms.

    The Metal category can also be used to represent metallic alloys, which may
    contain more than one chemical element.

    Examples:
    (i)   Copper (Cu)
    (ii)  Aluminum (Al)
    (iii) Brass (Copper-Zinc alloy)
    */
    Metal,

    /*
    Represents a polymer.

    A polymer is a substance composed of macromolecules whose structures
    generally contain multiple repetitions of units derived from smaller
    molecules.

    Different polymer chains may contain different numbers of structural
    units and can therefore have different molecular masses.

    Instead of representing every atom inside an entire polymer chain,
    a regular polymer can often be represented using a repeating structural unit.

    Examples:
    (i)   Polyethylene
    (ii)  Polypropylene
    (iii) Polyvinyl Chloride (PVC)
    */
    Polymer,

    /*
    Represents a protein.

    A protein is a biological macromolecule composed of one or more
    polypeptide chains.

    A polypeptide chain consists of amino acid residues connected to each
    other through peptide bonds.

    The structure of a protein can be described at different levels of
    structural organization:

    (i)   Primary Structure
    (ii)  Secondary Structure
    (iii) Tertiary Structure
    (iv)  Quaternary Structure, where applicable

    Although proteins are chemically classified as macromolecules and
    biological polymers, their structural complexity and biological
    characteristics may require specialized computational operations
    and structural representations.

    This is why Protein is being included as a separate category inside
    CatalogEntityKind.

    Examples:
    (i)   Hemoglobin
    (ii)  Insulin
    (iii) Collagen
    */
    Protein
}