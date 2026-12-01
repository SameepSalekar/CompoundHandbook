/*
Now, this is the category of the ChemicalEntity that I originally imagined 
when I first came up with the Compound Handbook project.

When students begin learning chemistry, after learning the basic ideas of atoms and the periodic
table, they are commonly introduced to molecules and different ways of representing molecular
structures.

This includes the following representations:
(i)   Molecular formulas
(ii)  Lewis-dot structures
(iii) Structural formulas
(iv)  Skeletal structures
(v)   Three-dimensional molecular geometries

A molecule is a discrete, electrically neutral group of two or more atoms that are chemically
bonded together, primarily through covalent bonds.

In a covalent bond, atoms share electrons with each other. Ionic bonding, on the other hand,
arises primarily from the electrostatic attraction between oppositely charged ions.

This makes a molecule fundamentally different from the other solid-state ChemicalEntity categories
such as IonicSolid, NetworkCovalentSolid, and Metal.

An ionic solid consists of an extended ionic lattice.

A network covalent solid consists of an extended network of covalently bonded atoms.

A metallic solid consists of an extended metallic structure involving delocalized electrons.

A molecule, however, has a defined group of atoms belonging to one discrete molecular unit.

When a molecular substance exists in a large quantity, the sample can therefore contain an enormous
number of these individual discrete molecules.

The individual molecules may interact with neighboring molecules through intermolecular forces,
such as London dispersion forces, dipole-dipole interactions, or hydrogen bonding where applicable,
rather than becoming one continuous covalently bonded structure.

Therefore, I have created Molecule as a separate ChemicalEntity category so that when the user enters
a molecular substance, the Compound Handbook can recognize it as a discrete molecular entity and
handle its molecular representations appropriately.
*/

/*
Simply storing the identifying information of a molecule would not provide the Compound Handbook
with information about the atoms present inside that molecule or how those atoms are connected
to each other.

For example, Ethanol and Dimethyl Ether both have the same molecular formula, C2H6O.

However, their atoms are connected differently.

Ethanol       -> CH3-CH2-OH
Dimethyl Ether -> CH3-O-CH3

Although both molecules contain the same number of carbon, hydrogen, and oxygen atoms,
their different atomic connectivity results in different molecular structures and properties.

This is why the Molecule class also contains a MolecularGraph object.

The MolecularGraph represents the molecular structure using the concepts of graph theory.

(i)  Atoms are represented as nodes or vertices.
(ii) Bonds are represented as edges connecting those vertices.

The MolecularGraph will therefore provide the Compound Handbook with information about the atoms
present inside a molecule and the bonding relationships between those atoms.

The Compound Handbook can later use this information when analyzing molecular connectivity,
identifying functional groups, validating molecular structures, and generating different
structural representations.
*/

/*
The Molecule class also contains a property called IsProtein.

Proteins are biological macromolecules composed of one or more polypeptide chains.

A polypeptide chain consists of amino acid residues connected through peptide bonds.

Although proteins are molecular entities, their large molecular structures and biological
characteristics may require different computational and structural treatment compared with
ordinary small molecules.

The IsProtein property therefore allows the Compound Handbook to explicitly indicate whether
a particular Molecule object represents a protein.

The IsProtein property does not itself analyze the MolecularGraph or determine whether the
molecule is a protein. Instead, it stores a classification value that can be supplied when
the Molecule object is initialized.
*/

/*
The following Molecule class represents a specific type of ChemicalEntity whose chemical entity
is a discrete molecule.

This class inherits from the ChemicalEntity base class.
Molecule will receive the common properties that were defined inside ChemicalEntity.

Molecule object = Id + DisplayName + Identifiers + Graph + IsProtein

The following three properties are inherited from the ChemicalEntity base class:
(i)   Id
(ii)  DisplayName
(iii) Identifiers

The following two properties are defined inside the Molecule class itself:
(i)  Graph
(ii) IsProtein

This will allow a Molecule object to contain the same basic identifying information as every other
ChemicalEntity while also storing the molecular structure and indicating whether the molecule
represents a protein.

The constructor in here has a 'public' access modifier, therefore a Molecule object can be directly
created from outside of the class.

The Molecule constructor receives four pieces of information:
(i)   Id
(ii)  DisplayName
(iii) Collection of ChemicalIdentifier objects
(iv)  MolecularGraph

The base(...) call then passes the first three arguments to the ChemicalEntity constructor,
which will initialize the inherited properties.

The MolecularGraph argument is used to initialize the Graph property inside the Molecule
constructor itself.

The IsProtein property can be initialized separately using an object initializer.
*/

namespace CompoundHandbook.Domain
{
    // Molecule inherits from the ChemicalEntity abstract base class
    public class Molecule : ChemicalEntity
    {
        /*
        Read-only property that stores the MolecularGraph associated with this Molecule object.

        MolecularGraph is a class itself, but is being used as the datatype of the Graph property.

        The MolecularGraph object contains the collection of Atom objects and the collection
        of Bond objects that represent the atoms present inside the molecule and the bonding
        relationships between those atoms.

        The Graph property contains only a 'getter' accessor.

        Therefore, the reference stored inside the Graph property cannot be reassigned from
        outside of the class after the Molecule object has been constructed.

        However, this does not mean that the MolecularGraph object itself is immutable.

        The contents of the MolecularGraph can still be modified through the methods provided
        by the MolecularGraph class.
        */
        public MolecularGraph Graph { get; }

        /*
        Property that indicates whether this Molecule object represents a protein.

        The datatype here is bool because the property can contain one of two Boolean values:

        (i)  true  -> The molecule is identified as a protein.
        (ii) false -> The molecule is not identified as a protein.

        Unlike the Graph property, the IsProtein property contains both a 'get' accessor
        and an 'init' accessor.

        The 'get' accessor allows the value of the property to be read from outside of the class.

        The 'init' accessor allows the value of the property to be assigned during the
        initialization of the Molecule object, but prevents the value from being reassigned
        through ordinary property assignment after the initialization has been completed.

        For example, a Molecule object representing a protein can be created using an
        object initializer:

        Molecule protein = new Molecule(id, displayName, identifiers, graph)
        {
            IsProtein = true
        };

        If no value is explicitly assigned to the IsProtein property during initialization,
        the property will contain false, which is the default value of the bool datatype.

        Therefore, a false value does not necessarily mean that the molecule has been
        analyzed and confirmed not to be a protein.
        */
        public bool IsProtein { get; init; }

        // The following constructor will be called whenever a new Molecule object gets created.
        /*
        The following constructor receives four parameters.

        The Id, DisplayName, and collection of ChemicalIdentifier objects are passed upwards
        to the ChemicalEntity constructor, which is being called by base(...).

        The MolecularGraph argument is assigned to the Graph property inside the body
        of the Molecule constructor.
        */
        public Molecule(string id, string displayName, IReadOnlyCollection<ChemicalIdentifier> identifiers, MolecularGraph graph) : base(id, displayName, identifiers)
        {
            // Stores the supplied MolecularGraph object in the Graph property.
            Graph = graph;
        }
    }
}