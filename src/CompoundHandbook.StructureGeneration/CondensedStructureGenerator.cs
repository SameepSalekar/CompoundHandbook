/*
A molecular formula describes the actual number of atoms of each element contained
inside one molecule.

However, a molecular formula does not necessarily provide information about how
those atoms are connected to each other.

For example, Ethanol and Dimethyl Ether both have the molecular formula C2H6O.

However, their condensed structural formulas are different.

Ethanol: CH3CH2OH
Dimethyl Ether: CH3OCH3

Although both molecules have the same elemental composition, their atoms are
connected differently.

These differences in molecular connectivity result in different molecular
structures and chemical properties.

A condensed structural formula provides information about molecular connectivity
without explicitly drawing every individual atom and chemical bond.

For example, instead of individually drawing the three hydrogen atoms bonded
to a carbon atom, those atoms can be represented together as CH3.

Consider the condensed structural formula of Propane:

CH3CH2CH3

The first and last carbon atoms are each bonded to three hydrogen atoms.
The middle carbon atom is bonded to two hydrogen atoms.

The sequence of these groups also provides information about the connectivity
between the carbon atoms.

This is why the CondensedStructureGenerator class is being created.

The purpose of this class is to convert the structured molecular information
contained inside a MolecularGraph object into a condensed textual representation
of the molecular structure.
*/

/*
The CondensedStructureGenerator must take several different aspects of a molecular
structure into consideration when generating its condensed structural formula.

(i) HYDROGEN ATOMS

In a condensed structural formula, hydrogen atoms bonded to another atom can
be represented together with that atom.

For example, a carbon atom bonded to three hydrogen atoms can be represented
as CH3, whereas a carbon atom bonded to two hydrogen atoms can be represented
as CH2.

In the context of molecular structure representation, atoms other than hydrogen
are commonly referred to as heavy atoms.

The term heavy atom in this context does not necessarily mean that the chemical
element has a particularly large atomic mass.

For example, Carbon, Nitrogen, and Oxygen are all considered heavy atoms when
distinguishing them from hydrogen atoms inside a molecular graph.

Instead of individually traversing and writing every hydrogen atom, the
CondensedStructureGenerator determines the number of hydrogen atoms bonded
to each heavy atom.

The generator then traverses the heavy atoms while representing their attached
hydrogen atoms as part of their textual representations.


(ii) BRANCHED MOLECULAR STRUCTURES

Not every molecular structure consists of one continuous unbranched chain.

For example, 2-Methylpropane contains a central carbon atom bonded to three
other carbon atoms and one hydrogen atom.

Its condensed structural formula can be represented as:

CH3CH(CH3)CH3

The parentheses indicate that an additional CH3 group is bonded to the carbon
atom preceding the parenthesized group.

The CondensedStructureGenerator uses parentheses to distinguish additional
structural branches from the continuation of the molecular structure.

Whenever the generator encounters multiple neighboring heavy atoms that are
not the parent atom, all but the last neighboring branch are enclosed inside
parentheses.

The last neighboring branch is written directly after the current atom's
textual representation.


(iii) DIFFERENT BOND ORDERS

Chemical bonds can have different bond orders.

In a condensed structural formula, single bonds are commonly implied rather
than explicitly represented using a bond character.

Double and triple bonds, however, can be explicitly represented to distinguish
them from single bonds.

For example:

Ethane: CH3CH3
Ethene: CH2=CH2
Ethyne: CH≡CH

The CondensedStructureGenerator therefore represents single bonds using an
empty string, double bonds using the '=' character, and triple bonds using
the '≡' character.

Other bond orders encountered during the traversal of the heavy-atom structure
are not supported by the current implementation.


(iv) CYCLIC MOLECULAR STRUCTURES

Some molecular structures contain rings.

For example, Cyclohexane contains six carbon atoms connected in a cyclic
structure.

Representing a cyclic molecular structure requires additional information
to indicate the connectivity associated with the closing of the ring.

The current implementation of CondensedStructureGenerator does not provide
a notation for representing ring closures.

Therefore, if the generator encounters a previously visited heavy atom while
traversing the molecular structure, it throws a NotSupportedException.

This also prevents the recursive traversal from repeatedly visiting the
same atoms inside a cyclic molecular structure.
*/

/*
The MolecularGraph class represents a molecular structure using the concepts
of graph theory.

(i)  Atom objects represent the vertices of the graph.
(ii) Bond objects represent the edges connecting those vertices.

The CondensedStructureGenerator must determine how to traverse these vertices
and edges in order to produce a textual representation of the molecular
structure.

The following implementation uses an approach known as Depth-First Search.

Depth-First Search is a graph traversal technique in which the traversal
continues along one branch of the graph before returning to explore the
remaining branches.

The generator begins its traversal from a selected heavy atom, which is
referred to as the root atom.

Whenever the generator encounters neighboring heavy atoms, it recursively
processes those atoms and their corresponding structural branches.

The textual representations returned by these recursive method calls are
then combined to produce the condensed structural formula.

The following information is maintained during the traversal:

(i)   The current Atom object being processed.

(ii)  The ID of the parent atom from which the current atom was reached.

(iii) A collection containing the IDs of the atoms that have already
      been visited.

(iv)  The number of hydrogen atoms bonded to each heavy atom.

The parent atom must be distinguished from the other neighboring atoms
because the connectivity represented by a chemical bond can be traversed
in either direction.

Without excluding the parent atom, the recursive traversal would immediately
attempt to return to the atom from which it arrived.

The collection of previously visited atom IDs is used to detect repeated
visits to heavy atoms, including those caused by cyclic molecular structures.
*/

/*
The following CondensedStructureGenerator class implements the
ICondensedStructureGenerator interface.

ICondensedStructureGenerator defines the contract for generating a condensed
textual structural representation from a MolecularGraph object.

The CondensedStructureGenerator class provides the actual implementation
of that operation.

The Generate method receives a MolecularGraph object, interprets its atomic
connectivity, and returns the generated condensed structural formula inside
a TextStructureRepresentation object.

The current implementation is intended to generate condensed structural
representations for supported molecular graphs whose atoms have zero formal
charge and whose heavy-atom structures are connected and acyclic.

The generator also requires hydrogen atoms to be explicitly represented
inside the MolecularGraph.

It does not independently determine the number of missing hydrogen atoms
from the expected valency of each heavy atom.

The generator does not independently determine whether the molecular graph
satisfies all chemical valency rules or whether the molecular structure
represents a chemically stable substance.

The generator also does not attempt to produce a canonical condensed
structural formula.

The resulting textual representation depends upon the starting atom,
the ordering of neighboring atoms, and the connectivity contained inside
the supplied MolecularGraph object.
*/

using CompoundHandbook.Domain;

namespace CompoundHandbook.StructureGeneration
{
    /*
    The following class implements the ICondensedStructureGenerator interface.

    The 'public' access modifier allows the class to be accessed by other
    parts of the Compound Handbook.

    The 'sealed' keyword prevents other classes from inheriting from
    CondensedStructureGenerator.

    The class provides the implementation of the Generate operation declared
    inside the ICondensedStructureGenerator interface.
    */
    public sealed class CondensedStructureGenerator : ICondensedStructureGenerator
    {
        /*
        The following method is responsible for generating a condensed textual
        structural representation from the supplied MolecularGraph object.

        The method receives a MolecularGraph object containing the atoms and
        bonds associated with the molecular structure.

        The return datatype is TextStructureRepresentation.

        The following operations are performed by this method:

        (i)   Determines whether the supplied molecular graph satisfies the
              restrictions imposed by the current implementation.

        (ii)  Retrieves the heavy atoms contained inside the molecular graph.

        (iii) Determines the number of hydrogen atoms bonded to each heavy atom.

        (iv)  Selects a starting atom for the molecular graph traversal.

        (v)   Recursively traverses the heavy-atom structure and generates
              the corresponding textual representation.

        (vi)  Performs an additional check to determine whether the number
              of represented atoms agrees with the number of atoms contained
              inside the molecular graph.

        (vii) Returns the resulting condensed structural formula inside a
              TextStructureRepresentation object.
        */
        public TextStructureRepresentation Generate(MolecularGraph graph)
        {
            /*
            ArgumentNullException.ThrowIfNull() determines whether the supplied
            MolecularGraph reference is null.

            If graph contains null, an ArgumentNullException will be thrown.

            This prevents the method from attempting to access the properties
            and methods of a nonexistent MolecularGraph object.
            */
            ArgumentNullException.ThrowIfNull(graph);

            /*
            Determines whether the supplied MolecularGraph satisfies the initial
            restrictions imposed by the generator.

            The following expression:

            graph.Atoms.Count is 0 or > 256

            uses a constant pattern and a relational pattern combined using
            the 'or' pattern.

            The expression is satisfied if the molecular graph contains no atoms
            or contains more than 256 atoms.

            Any() is a LINQ method that determines whether at least one element
            contained inside a collection satisfies a particular condition.

            The lambda expression:

            atom => atom.FormalCharge != 0

            determines whether a particular Atom object has a nonzero formal charge.

            Therefore, the molecular graph will be rejected if at least one of
            its atoms has a nonzero formal charge.

            This restriction is more specific than simply requiring the overall
            molecular charge to be zero.

            A molecule can have an overall charge of zero while still containing
            atoms with nonzero formal charges.

            For example, a zwitterion can contain positively and negatively charged
            groups whose charges cancel each other.

            Such a molecular graph would also be rejected by this condition.
            */
            if (graph.Atoms.Count is 0 or > 256 || graph.Atoms.Any(atom => atom.FormalCharge != 0))
            {
                /*
                A NotSupportedException indicates that the supplied molecular
                graph cannot be processed under the restrictions imposed by
                the current implementation.

                This does not necessarily mean that the supplied molecular
                structure is chemically invalid.
                */
                throw new NotSupportedException("Condensed notation requires a supported neutral molecular graph.");
            }

            /*
            Retrieves all of the non-hydrogen atoms contained inside the
            supplied MolecularGraph object.

            Where() is a LINQ method that filters the elements of a collection
            according to a supplied condition.

            The lambda expression:

            atom => atom.Element.Symbol != "H"

            selects only those Atom objects whose associated chemical element
            is not Hydrogen.

            ToArray() evaluates the filtered sequence and stores the resulting
            Atom objects inside an array.

            Hydrogen atoms are excluded from this array because their contributions
            to the condensed structural formula will be represented as part of
            the textual representations of the heavy atoms to which they are bonded.
            */
            var heavyAtoms = graph.Atoms.Where(atom => atom.Element.Symbol != "H").ToArray();

            /*
            A Hydrogen molecule is a special case because it does not contain
            any heavy atoms.

            A Hydrogen molecule consists of two hydrogen atoms connected through
            a single covalent bond.

            Its condensed textual representation can be written as H2.

            Since the ordinary traversal performed by the generator begins at
            a heavy atom, this particular molecular structure must be handled
            separately.

            The following condition checks whether:

            (i)   The heavyAtoms array contains no atoms.
            (ii)  The molecular graph contains exactly two atoms.
            (iii) The molecular graph contains exactly one bond whose BondOrder
                  is Single.

            SingleOrDefault() is a LINQ method that returns the only element
            contained inside a sequence or the default value if the sequence
            is empty.

            If the sequence contains more than one element, SingleOrDefault()
            throws an InvalidOperationException.

            The '?.' operator is known as the null-conditional operator.

            If SingleOrDefault() returns null, the Order property will not be
            accessed and the expression will evaluate to null.
            */
            if (heavyAtoms.Length == 0 &&
                graph.Atoms.Count == 2 &&
                graph.Bonds.SingleOrDefault()?.Order == BondOrder.Single)
            {
                /*
                Returns a TextStructureRepresentation object containing H2.

                The following statement uses a target-typed new expression.

                Since the return datatype of the Generate method is
                TextStructureRepresentation, the compiler can determine
                which datatype must be instantiated.
                */
                return new("H2");
            }

            /*
            Determines whether the molecular graph contains only hydrogen atoms
            but does not satisfy the previously defined special case for H2.

            Since the remaining algorithm requires at least one heavy atom
            from which to begin the traversal, these molecular graphs are
            not supported by the current implementation.
            */
            if (heavyAtoms.Length == 0)
            {
                throw new NotSupportedException("Condensed notation is unavailable for this hydrogen graph.");
            }

            /*
            Determines the number of hydrogen atoms directly connected to
            each heavy atom.

            ToDictionary() is a LINQ method that creates a dictionary from
            the elements contained inside a sequence.

            The following dictionary associates the internal ID of each heavy
            atom with the number of hydrogen atoms bonded to that atom.

            The datatype of the resulting dictionary is Dictionary<int, int>.

            The first lambda expression:

            atom => atom.Id

            determines the key associated with each dictionary entry.

            The second lambda expression:

            atom => graph.GetNeighbors(atom.Id).Count(neighbor => neighbor.Element.Symbol == "H")

            determines the value associated with each dictionary entry.

            GetNeighbors() retrieves the Atom objects directly connected to
            the supplied atom through chemical bonds.

            Count() determines how many of those neighboring Atom objects
            represent Hydrogen.

            For example, consider the condensed structural formula of Ethanol:

            CH3CH2OH

            Assuming that the first carbon atom has an ID of 1, the second
            carbon atom has an ID of 2, and the oxygen atom has an ID of 3,
            the resulting dictionary would contain:

            Key = 1, Value = 3
            Key = 2, Value = 2
            Key = 3, Value = 1

            The generator determines these hydrogen counts using the hydrogen
            atoms explicitly represented inside the MolecularGraph.

            It does not calculate missing hydrogen atoms using the expected
            valency of the heavy atoms.
            */
            var hydrogens = heavyAtoms.ToDictionary(atom => atom.Id, atom => graph.GetNeighbors(atom.Id).Count(neighbor => neighbor.Element.Symbol == "H"));

            /*
            Determines which heavy atom should be used as the starting point
            of the molecular graph traversal.

            The starting atom is referred to as the root atom.

            The following statement uses three ordering criteria.

            (i) FIRST ORDERING CRITERION

            OrderByDescending(atom => atom.Element.Symbol == "C")

            The lambda expression returns true if the Atom object represents
            Carbon and false otherwise.

            Ordering these Boolean values in descending order places carbon
            atoms before non-carbon atoms.

            Therefore, if the molecular graph contains carbon atoms, a carbon
            atom will be preferred as the starting atom.


            (ii) SECOND ORDERING CRITERION

            ThenByDescending(atom => hydrogens[atom.Id])

            Among atoms having the same priority under the first ordering
            criterion, the atoms are ordered according to the number of
            hydrogen atoms bonded to them.

            Atoms with more attached hydrogen atoms are placed before atoms
            with fewer attached hydrogen atoms.

            For many ordinary hydrocarbon structures, this helps select a
            terminal carbon atom as the starting point.


            (iii) THIRD ORDERING CRITERION

            ThenBy(atom => atom.Id)

            If multiple atoms have the same priority under the first two
            ordering criteria, they are ordered according to their internal
            atom IDs in ascending order.

            First() retrieves the first Atom object from the resulting
            ordered sequence.

            Since the generator has already verified that at least one heavy
            atom exists, the resulting sequence will not be empty.

            This ordering procedure is a heuristic used to select a suitable
            starting atom.

            It does not determine the longest carbon chain according to
            systematic chemical nomenclature rules and does not guarantee
            a canonical condensed structural formula.
            */
            var root = heavyAtoms.OrderByDescending(atom => atom.Element.Symbol == "C").ThenByDescending(atom => hydrogens[atom.Id]).ThenBy(atom => atom.Id).First();

            /*
            Creates a HashSet containing integer atom IDs.

            HashSet<T> is a .NET generic collection that stores unique elements.

            Unlike a List<T>, a HashSet<T> does not allow multiple occurrences
            of the same value to be stored.

            The visited HashSet is used to record the IDs of the heavy atoms
            that have already been processed during the molecular graph traversal.

            This allows the generator to detect whether a recursive method call
            attempts to visit an atom that has already been processed.
            */
            var visited = new HashSet<int>();

            /*
            Begins the recursive traversal of the molecular graph using the
            previously selected root atom.

            The Write method receives two arguments:

            (i)  root : The starting Atom object.
            (ii) null : Indicates that the root atom does not have a parent
                        atom in the traversal.

            The Write method recursively generates the condensed textual
            representation of the molecular structure reachable from the
            root atom through heavy-atom connections.

            The resulting string is stored inside the variable called text.
            */
            var text = Write(root, null);

            /*
            After the recursive traversal has been completed, the generator
            performs an additional check to determine whether the number
            of represented atoms agrees with the number of atoms contained
            inside the MolecularGraph.

            visited.Count represents the number of distinct heavy atoms
            visited during the traversal.

            hydrogens.Values.Sum() represents the sum of the hydrogen-neighbor
            counts associated with all heavy atoms.

            For an ordinary molecular graph in which every hydrogen atom
            is bonded to exactly one heavy atom:

            Total Represented Atoms = Visited Heavy Atoms + Attached Hydrogen Atoms

            For example, consider Ethanol:

            CH3CH2OH

            Number of visited heavy atoms = 3

            Number of attached hydrogen atoms = 3 + 2 + 1 = 6

            Total number of represented atoms = 3 + 6 = 9

            The molecular formula of Ethanol is C2H6O, which contains a total
            of 9 atoms.

            If the calculated number of represented atoms does not equal
            the number of atoms contained inside the MolecularGraph, the
            generator rejects the molecular structure.

            This check is intended to detect disconnected molecular structures
            or atoms that have not been represented.

            However, this check assumes that hydrogen atoms are represented
            through ordinary hydrogen-to-heavy-atom connectivity.

            It is therefore not a general connectivity validation algorithm
            for arbitrary molecular graphs.
            */
            if (visited.Count + hydrogens.Values.Sum() != graph.Atoms.Count)
            {
                throw new NotSupportedException("Condensed notation requires a connected molecular graph.");
            }

            /*
            Creates and returns a TextStructureRepresentation object containing
            the generated condensed structural formula.

            The datatype of the object being created is inferred from the
            return datatype of the Generate method.
            */
            return new(text);

            /*
            The following Write method is a local function.

            A local function is a function declared inside another method
            rather than directly inside the class.

            Since Write is declared inside Generate, it can access the local
            variables and parameters belonging to the Generate method.

            These include:

            (i)   graph
            (ii)  hydrogens
            (iii) visited

            The Write method is recursive because it calls itself to generate
            the textual representations of neighboring atoms and their
            corresponding structural branches.

            The following method receives two parameters:

            (i) atom

                The current Atom object whose textual representation is
                being generated.

            (ii) parent

                 The internal ID of the atom from which the traversal
                 arrived at the current atom.

            The datatype of parent is int?.

            Unlike an ordinary int, int? is a nullable value type.

            Therefore, parent can contain either an integer atom ID or null.

            A null value is used for the root atom because the traversal
            did not arrive at the root atom from another atom.

            The return datatype is string because each invocation of Write
            generates a textual representation of the current atom and its
            associated structural branches.
            */
            string Write(Atom atom, int? parent)
            {
                /*
                Attempts to add the internal ID of the current atom to the
                visited HashSet.

                HashSet<T>.Add() returns a Boolean value.

                A return value of true indicates that the supplied value was
                not already present and was successfully added to the HashSet.

                A return value of false indicates that the supplied value
                was already present inside the HashSet.

                The logical NOT operator reverses the Boolean value returned
                by Add().

                Therefore, the following condition is satisfied if the
                current atom has already been visited.

                Since the parent atom is excluded from subsequent recursive
                calls, revisiting another heavy atom can indicate the presence
                of a cyclic molecular structure.

                The current implementation does not support ring-closure
                notation and therefore rejects such molecular structures.
                */
                if (!visited.Add(atom.Id))
                {
                    throw new NotSupportedException("Condensed notation for rings is unavailable.");
                }

                /*
                Retrieves the number of hydrogen atoms associated with
                the current heavy atom.

                The internal ID of the current atom is used as the key
                when accessing the hydrogens dictionary.
                */
                int count = hydrogens[atom.Id];

                /*
                Generates the initial textual representation associated
                with the current heavy atom.

                Atom Label = Element Symbol + Attached Hydrogen Representation

                The following statement uses a switch expression to determine
                how the hydrogen atoms should be represented.

                If count is 0, an empty string is returned because there
                are no hydrogen atoms bonded to the current heavy atom.

                If count is 1, the string "H" is returned because chemical
                notation commonly omits a numerical subscript of 1.

                The underscore represents a discard pattern that matches
                the remaining values.

                Since count represents the number of neighboring hydrogen
                atoms, the remaining values are counts greater than or
                equal to 2.

                String interpolation is used to insert the numerical
                hydrogen count after the chemical symbol H.

                For example, a carbon atom bonded to three hydrogen atoms
                will have the textual representation CH3.

                Similarly, an oxygen atom bonded to one hydrogen atom
                will have the textual representation OH.

                The resulting label initially represents only the current
                heavy atom and its attached hydrogen atoms.

                The textual representations of its neighboring heavy
                atoms will be appended later.
                */
                string label = atom.Element.Symbol + (count switch { 0 => "", 1 => "H", _ => $"H{count}" });

                /*
                Retrieves and organizes the bonds connecting the current
                atom to its neighboring heavy atoms.

                The following statement performs several operations
                using LINQ.


                (i) RETRIEVING THE CONNECTED BONDS

                graph.GetBondsForAtom(atom.Id)

                Retrieves the Bond objects associated with the current atom.


                (ii) DETERMINING THE NEIGHBORING ATOM

                Each Bond object contains the internal IDs of the two
                atoms connected by that bond.

                The following conditional expression:

                bond.Atom1Id == atom.Id ? bond.Atom2Id : bond.Atom1Id

                determines which endpoint of the bond represents the
                neighboring atom.

                If Atom1Id represents the current atom, Atom2Id represents
                the neighboring atom.

                Otherwise, Atom1Id represents the neighboring atom.

                The GetAtom method is then used to retrieve the corresponding
                Atom object from the MolecularGraph.

                The '!' following GetAtom(...) is known as the null-forgiving
                operator.

                The null-forgiving operator suppresses nullable-reference-type
                warnings associated with the expression.

                However, it does not perform a runtime null check.

                The generator therefore assumes that every Bond object
                references Atom objects that exist inside the MolecularGraph.


                (iii) CREATING A TUPLE

                Select() projects each Bond object into a tuple containing
                two named elements.

                The first element, Bond, stores the original Bond object.

                The second element, Neighbor, stores the neighboring Atom
                object associated with that bond.

                This allows the generator to retain both the neighboring
                atom and the bond connecting it to the current atom.


                (iv) FILTERING THE NEIGHBORING ATOMS

                Where() excludes the following neighboring atoms:

                (a) The parent atom from which the traversal arrived.
                (b) Hydrogen atoms.

                The parent atom is excluded to prevent the recursive traversal
                from immediately returning along the bond through which
                it arrived.

                Hydrogen atoms are excluded because their contributions
                have already been included inside the textual representation
                of the current heavy atom.

                Previously visited heavy atoms other than the parent atom
                are not excluded by this filtering operation.

                Instead, the Write method detects them through the visited
                HashSet, allowing cyclic molecular structures to be rejected.


                (v) ORDERING THE REMAINING NEIGHBORING ATOMS

                OrderBy(edge => edge.Neighbor.Element.Symbol == "C")

                The lambda expression returns true if the neighboring
                atom represents Carbon and false otherwise.

                Since OrderBy uses ascending ordering, non-carbon atoms
                are placed before carbon atoms.

                ThenBy(edge => edge.Neighbor.Id)

                If multiple neighboring atoms have the same priority under
                the first ordering criterion, their internal atom IDs
                are used to determine their order.

                Since the last neighboring branch will be written without
                parentheses, this ordering tends to preserve a carbon-containing
                continuation of the molecular structure when one is available.

                However, this does not guarantee that the longest carbon
                chain will be selected.


                (vi) CREATING THE ARRAY

                ToArray() evaluates the resulting sequence and stores
                the ordered tuples inside an array.

                The resulting array contains the bonds and neighboring
                heavy atoms that must be processed recursively.
                */
                var branches = graph.GetBondsForAtom(atom.Id).Select(bond => (Bond: bond, Neighbor: graph.GetAtom(bond.Atom1Id == atom.Id ? bond.Atom2Id : bond.Atom1Id)!)).Where(edge => edge.Neighbor.Id != parent && edge.Neighbor.Element.Symbol != "H").OrderBy(edge => edge.Neighbor.Element.Symbol == "C").ThenBy(edge => edge.Neighbor.Id).ToArray();

                /*
                Iterates through each neighboring branch contained inside
                the branches array.

                The index variable identifies the position of the branch
                currently being processed.

                The index is also required to determine whether the current
                branch is the last branch contained inside the array.

                All branches except the last branch will be enclosed inside
                parentheses when their textual representations are appended
                to the current atom's textual representation.
                */
                for (int index = 0; index < branches.Length; index++)
                {
                    /*
                    The following statement uses tuple deconstruction.

                    Each element inside the branches array contains two values:

                    (i)  A Bond object.
                    (ii) A neighboring Atom object.

                    Tuple deconstruction assigns these two values to the
                    variables called bond and neighbor.
                    */
                    var (bond, neighbor) = branches[index];

                    /*
                    Determines the textual representation of the bond
                    connecting the current atom to the neighboring atom.

                    BondOrder is an enumeration that identifies the order
                    or category of a chemical bond.

                    The following switch expression converts the BondOrder
                    value into its corresponding textual bond marker.

                    (i)   BondOrder.Single is represented using an empty string.
                    (ii)  BondOrder.Double is represented using "=".
                    (iii) BondOrder.Triple is represented using "≡".

                    Single bonds are represented using an empty string
                    because they are implied in the condensed notation
                    generated by this class.

                    Double and triple bonds are represented explicitly
                    to distinguish them from single bonds.

                    The underscore represents a discard pattern that
                    matches any remaining BondOrder values.

                    If an unsupported bond order is encountered, a
                    NotSupportedException is thrown.
                    */
                    string mark = bond.Order switch
                    {
                        BondOrder.Single => "",
                        BondOrder.Double => "=",
                        BondOrder.Triple => "≡",
                        _ => throw new NotSupportedException($"Condensed notation for {bond.Order} bonds is unavailable.")
                    };

                    /*
                    Recursively generates the textual representation of
                    the neighboring atom and its associated structural
                    branches.

                    The recursive call receives two arguments:

                    (i) neighbor

                        The neighboring Atom object that must now be processed.

                    (ii) atom.Id

                         The internal ID of the current atom, which will
                         become the parent of the neighboring atom during
                         the recursive call.

                    The textual bond marker is placed before the string
                    returned by Write.

                    For example, consider a carbon atom connected through
                    a double bond to another carbon atom whose textual
                    representation is CH2.

                    The bond marker will contain "=" and the recursive
                    call will return "CH2".

                    Therefore, the resulting branch will be represented
                    as "=CH2".

                    Since Write is recursive, the returned string may
                    contain the representations of several connected
                    atoms rather than just one atom.
                    */
                    string branch = mark + Write(neighbor, atom.Id);

                    /*
                    Determines whether the current branch is the last
                    branch contained inside the branches array.

                    Since arrays in C# use zero-based indexing, the index
                    of the last branch is equal to branches.Length - 1.

                    If the current branch is the last branch, its textual
                    representation is appended directly to label.

                    Otherwise, its textual representation is enclosed
                    inside parentheses before being appended to label.

                    For example, suppose the current atom has the initial
                    textual representation CH and has two neighboring
                    branches, each represented as CH3.

                    The first branch will be enclosed inside parentheses,
                    producing the intermediate representation CH(CH3).

                    The second branch will then be appended directly,
                    producing the representation CH(CH3)CH3.

                    The parentheses distinguish an additional structural
                    branch from the continuation of the molecular structure.

                    The += operator appends the resulting string to the
                    existing value of label.

                    Since strings are immutable in C#, this operation
                    assigns the resulting string to label rather than
                    modifying the original string object.
                    */
                    label += index == branches.Length - 1 ? branch : $"({branch})";
                }

                /*
                Returns the completed textual representation of the current
                atom and the structural branches processed through its
                recursive method calls.

                When the current atom has no remaining neighboring heavy
                atoms, the for loop does not execute.

                In that case, Write returns only the textual representation
                of the current atom and its attached hydrogen atoms.

                This provides the terminating condition for ordinary
                recursive traversal along an acyclic molecular structure.

                As each recursive invocation of Write finishes, its returned
                textual representation is incorporated into the textual
                representation being generated by the calling invocation.

                This continues until the original invocation of Write
                returns the completed condensed structural formula.
                */
                return label;
            }
        }
    }
}