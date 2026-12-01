/*
Chemical substances can be classified into different chemical categories according to
their composition, molecular structure, functional groups, and chemical properties.

For example, Ethanol and Dimethyl Ether have the same molecular formula, C2H6O,
but belong to different functional-group categories because their atoms are
connected differently.

Ethanol contains a hydroxyl group bonded to a saturated carbon atom, whereas
Dimethyl Ether contains an oxygen atom bonded to two carbon atoms.

Therefore, knowing the molecular formula of a chemical substance is not always
sufficient to determine its chemical classification.

The Compound Handbook must also examine the structural information contained
inside the MolecularGraph associated with a Molecule object.

This is why the StructuralCategoryRule class is being created.

The purpose of this class is to examine the chemical elements, formal charges,
bond orders, and connectivity of a molecular structure to identify certain
structural characteristics associated with different chemical categories.

The current implementation attempts to identify the following chemical categories:

(i) Organic
(ii) Biomacromolecule
(iii) Hydrocarbon
(iv) Alcohol
(v) Acid
(vi) Base
(vii) Aromatic

These categories are not necessarily mutually exclusive.

For example, Benzene is both a hydrocarbon and an aromatic compound, while
Ethanol is both an organic compound and an alcohol.

A single molecular structure can therefore contribute to multiple chemical
categories.

The structural conditions implemented inside this class represent a limited
collection of classification rules rather than a comprehensive system for
identifying every possible chemical functional group or chemical property.
*/

/*
STRUCTURAL CLASSIFICATION OF CHEMICAL SUBSTANCES

HYDROCARBONS

A hydrocarbon is a compound composed exclusively of Carbon and Hydrogen.

Hydrocarbons can have different structural arrangements and different types
of chemical bonds.

Some common categories of hydrocarbons include:

(i) Alkanes, which contain only single carbon-carbon bonds.
(ii) Alkenes, which contain at least one carbon-carbon double bond.
(iii) Alkynes, which contain at least one carbon-carbon triple bond.
(iv) Aromatic hydrocarbons, which contain aromatic molecular systems.

Examples of hydrocarbons include:

Methane: CH4
Ethane: C2H6
Ethene: C2H4
Ethyne: C2H2
Benzene: C6H6

The current implementation identifies a molecular structure as a hydrocarbon
if it contains at least one carbon atom, contains no elements other than
Carbon and Hydrogen, and has a formal charge of zero on every atom.

The formal-charge restriction represents an additional condition imposed
by this particular classification rule.

The rule does not independently validate the valency or chemical stability
of the molecular structure.


ALCOHOLS

Alcohols are organic compounds containing at least one hydroxyl group
bonded to a saturated carbon atom.

A hydroxyl group consists of an oxygen atom bonded to a hydrogen atom.

The general structural representation of an alcohol is:

R-OH

In this representation, R represents an organic group connected to the
hydroxyl group through a saturated carbon atom.

For example:

Methanol: CH3OH
Ethanol: CH3CH2OH
Propan-2-ol: CH3CH(OH)CH3

The presence of an oxygen-hydrogen bond alone is not sufficient to
classify a molecular structure as an alcohol.

For example, Water contains oxygen-hydrogen bonds but is not an alcohol.

Similarly, the hydroxyl group associated with a carboxylic acid is not
classified as an alcoholic hydroxyl group.

The current implementation attempts to identify an alcohol by examining
the connectivity of a neutral oxygen atom having exactly two single bonds.

One of its neighboring atoms must be Hydrogen, and another neighboring
atom must be Carbon.

The carbon atom must have only single bonds associated with it.

This condition is used as a simplified structural approximation for
identifying a hydroxyl group bonded to a saturated carbon atom.

The rule does not independently verify that the carbon atom has a
complete tetrahedral bonding environment or the expected valency.


CARBOXYLIC ACIDS

A carboxylic acid is an organic compound containing at least one
carboxyl group.

A carboxyl group consists of a carbon atom that is double-bonded to
an oxygen atom and single-bonded to a hydroxyl group.

The general structural representation of a carboxylic acid is:

R-C(=O)-OH

The carbon-oxygen double bond is referred to as a carbonyl group.

A carbonyl group can be represented as:

C=O

The combination of a carbonyl group and a hydroxyl group attached to
the same carbon atom forms the characteristic structural arrangement
associated with a carboxyl group.

Examples of carboxylic acids include:

Methanoic Acid: HCOOH
Ethanoic Acid: CH3COOH
Propanoic Acid: CH3CH2COOH

The hydrogen atom associated with the hydroxyl portion of a carboxyl
group can be donated as a proton during an acid-base reaction.

The current implementation identifies a potential acidic structural
group by searching for a hydroxyl oxygen bonded to a carbon atom that
also has a double bond to another oxygen atom.

When this structural arrangement is identified, ChemicalCategory.Acid
is added to the collection of classification contributions.

However, not every acid contains a carboxyl group.

For example, Hydrochloric Acid, Sulfuric Acid, and Phosphoric Acid
do not contain carboxyl groups.

Therefore, this rule identifies certain acidic structural arrangements
rather than determining whether every possible chemical substance
behaves as an acid.


AMINES AND BASIC FUNCTIONAL GROUPS

According to the Bronsted-Lowry definition, a base is a chemical
species capable of accepting a proton.

According to the Lewis definition, a base is a chemical species
capable of donating an electron pair to form a chemical bond.

Many nitrogen-containing compounds exhibit basic chemical behavior
because a lone electron pair associated with a nitrogen atom can
participate in the formation of an additional chemical bond.

Amines are organic derivatives of Ammonia in which one or more of
the hydrogen atoms have been replaced by organic groups.

Amines are commonly classified according to the number of organic
groups directly bonded to the nitrogen atom.

(i) Primary amines contain one organic group bonded to the nitrogen atom and are commonly represented as R-NH2.
(ii) Secondary amines contain two organic groups bonded to the nitrogen atom and are commonly represented as R2NH.
(iii) Tertiary amines contain three organic groups bonded to the nitrogen atom and are commonly represented as R3N.

Examples include:

Methylamine: CH3NH2
Dimethylamine: (CH3)2NH
Trimethylamine: (CH3)3N

The current implementation searches for neutral nitrogen atoms
having exactly three single bonds.

Every atom directly bonded to the nitrogen atom must either be
Hydrogen or a carbon atom whose associated bonds are exclusively
single bonds.

This allows the rule to identify certain saturated amine-like
structural arrangements.

The rule can also identify Ammonia as a base because its nitrogen
atom is bonded to three hydrogen atoms.

Requiring neighboring carbon atoms to have exclusively single bonds
helps exclude certain nitrogen-containing functional groups whose
nitrogen atoms are directly bonded to carbonyl carbon atoms.

For example, the nitrogen atom associated with an amide is directly
bonded to a carbonyl carbon atom.

The lone electron pair associated with an amide nitrogen can
participate in resonance with the adjacent carbonyl group.

This electron delocalization generally makes amides considerably
less basic than ordinary aliphatic amines.

However, the implemented structural conditions do not constitute
a comprehensive determination of chemical basicity.

The rule does not calculate electron-pair availability, resonance
stabilization, proton affinity, equilibrium constants, or pKa values.

It also does not identify every possible nitrogen-containing base
or bases associated with elements other than Nitrogen.
*/

/*
AROMATICITY

Aromaticity is a chemical property associated with the delocalization
of electrons within certain cyclic conjugated molecular systems.

According to the conventional Huckel rule, a planar, cyclic, fully
conjugated molecular system can exhibit aromaticity when it contains
4n + 2 pi electrons, where n is a nonnegative integer.

For example:

n = 0 produces 2 pi electrons.
n = 1 produces 6 pi electrons.
n = 2 produces 10 pi electrons.
n = 3 produces 14 pi electrons.

Benzene is one of the most common examples of an aromatic compound.

Molecular Formula: C6H6

Benzene contains six carbon atoms arranged inside a cyclic molecular
structure with six delocalized pi electrons.

A Kekule representation of Benzene describes its cyclic connectivity
using alternating single and double carbon-carbon bonds.

However, the actual electronic structure of Benzene cannot be completely
described using three permanently localized single bonds and three
permanently localized double bonds.

The pi electrons are delocalized throughout the conjugated ring system.

Aromatic molecular structures can also contain elements other than Carbon.

For example, Pyridine contains a six-membered aromatic ring consisting
of five carbon atoms and one nitrogen atom.

The current implementation attempts to identify certain six-membered
aromatic molecular structures by examining the chemical connectivity
and bond orders contained inside a MolecularGraph.

The implemented rule searches for either of the following structural arrangements:

(i) A six-membered ring of formally neutral carbon or nitrogen atoms containing alternating single and double bonds.
(ii) A six-membered ring of formally neutral carbon or nitrogen atoms whose connecting bonds are all explicitly classified as aromatic.

These conditions allow the rule to recognize certain representations
of aromatic compounds such as Benzene and Pyridine.

However, aromaticity cannot generally be determined solely by identifying
a six-membered ring with alternating single and double bonds.

A comprehensive determination of aromaticity may require examining:

(i) The cyclic connectivity of the molecular system.
(ii) The continuity of the conjugated orbital system.
(iii) The number of electrons participating in the conjugated system.
(iv) The geometrical arrangement and planarity of the molecular system.
(v) The participation of lone electron pairs and formally charged atoms in electron delocalization.

The current implementation does not independently examine these
electronic and geometrical characteristics.

It also does not identify aromatic rings of every possible size
or rings containing every possible heteroatom.

For example, Furan, Thiophene, and Pyrrole contain five-membered
aromatic rings that are outside the structural conditions implemented
by this particular rule.

Therefore, HasAromaticRing represents a restricted structural-pattern
recognition algorithm rather than a comprehensive aromaticity-perception
algorithm.
*/

/*
GRAPH TRAVERSAL AND BACKTRACKING

A molecular structure can be represented mathematically using a graph.

In a MolecularGraph:

(i) Each atom corresponds to a vertex of the graph.
(ii) Each chemical bond corresponds to an edge connecting two vertices.
(iii) The bond order represents an additional property associated with an edge.

A molecular ring corresponds to a cyclic path through the graph.

A cyclic path is formed when a sequence of connected vertices eventually
returns to its starting vertex.

The StructuralCategoryRule uses a recursive graph-traversal algorithm
to search for certain six-membered molecular rings.

The traversal follows a depth-first search approach.

Depth-first search explores a particular path through a graph before
returning to an earlier vertex to investigate alternative paths.

During the traversal, the algorithm maintains a collection of atom IDs
belonging to the current path.

This collection prevents the same atom from being repeatedly included
inside a single candidate ring.

When a particular path does not produce the required cyclic structure,
the algorithm removes the most recently added atom from the collection
and investigates another possible path.

This operation is referred to as backtracking.

For example, consider a candidate path containing the atom IDs:

Current Path = { 1, 2, 3, 4 }

If atom 4 does not lead to a valid continuation of the candidate ring,
its ID can be removed from the current path.

Current Path = { 1, 2, 3 }

The algorithm can then investigate another atom connected to atom 3.

The current implementation restricts the traversal to six distinct
atoms and examines whether the bond orders satisfy the required
aromatic-ring pattern.

This restriction prevents the recursive traversal from continuing
indefinitely through larger molecular structures.
*/

using CompoundHandbook.Domain;

namespace CompoundHandbook.Classification;

/*
The following StructuralCategoryRule class implements the
IChemicalClassificationRule interface.

IChemicalClassificationRule defines the contract associated with
components responsible for contributing to the classification of
chemical entities.

StructuralCategoryRule provides a particular implementation of that
contract by examining structural information associated with molecules.

The 'public' access modifier allows the class to be accessed by
other parts of the Compound Handbook.

The 'sealed' keyword prevents other classes from inheriting from
StructuralCategoryRule.
*/
public sealed class StructuralCategoryRule : IChemicalClassificationRule
{
    /*
    The following Evaluate method examines a ChemicalEntity object
    and determines which chemical categories can be contributed
    by the structural classification rule.

    The method receives a ChemicalEntity object through the
    parameter named entity.

    ChemicalEntity represents the common base class associated
    with different types of chemical entities.

    However, the structural conditions implemented inside this
    class require access to the MolecularGraph associated with
    a Molecule object.

    The return datatype is ChemicalClassificationContribution.

    A ChemicalClassificationContribution represents the classification
    information contributed by an individual classification rule.

    The method can contribute multiple chemical categories because
    a molecular structure may satisfy more than one of the implemented
    structural conditions.
    */
    public ChemicalClassificationContribution Evaluate(ChemicalEntity entity)
    {
        /*
        Determines whether the supplied ChemicalEntity object is
        an instance of the Molecule class.

        The following expression:

        entity is not Molecule molecule

        uses C# pattern matching to examine the runtime type of
        the supplied object.

        If the supplied entity is a Molecule, the pattern variable
        named molecule provides access to that object as a
        Molecule reference.

        This allows the subsequent operations to access the Graph
        and IsProtein properties associated with the Molecule class.

        If the supplied entity is not a Molecule, the structural
        classification rule does not perform any further analysis.

        The following expression:

        new([], [])

        uses target-typed object creation and collection expressions.

        The return datatype of Evaluate allows the compiler to
        determine that a ChemicalClassificationContribution object
        must be constructed.

        The two empty collection expressions indicate that this
        rule is not contributing any entries to either collection
        associated with the returned classification contribution.

        This does not mean that the chemical entity cannot be
        classified by another chemical classification rule.
        */
        if (entity is not Molecule molecule)
        {
            return new([], []);
        }

        /*
        Retrieves the MolecularGraph associated with the supplied
        Molecule object.

        The MolecularGraph contains the atoms and chemical bonds
        required to examine the structural characteristics of
        the molecule.
        */
        var graph = molecule.Graph;

        /*
        Creates an initially empty collection of ChemicalCategory
        enumeration values.

        List<ChemicalCategory> is a generic collection that allows
        ChemicalCategory values to be added dynamically as different
        structural characteristics are identified.

        Since the molecular structure can satisfy multiple structural
        conditions, the collection is not restricted to containing
        a single chemical category.

        The Add() method will be used throughout the classification
        process to record the identified categories.
        */
        var categories = new List<ChemicalCategory>();

        /*
        Examines the IsProtein property associated with the
        supplied Molecule object.

        Proteins are biological macromolecules composed of amino
        acid residues connected primarily through peptide bonds.

        Proteins are generally classified as organic compounds
        and biological macromolecules.

        If the IsProtein property is true, the following categories
        are added to the collection:

        (i) ChemicalCategory.Organic
        (ii) ChemicalCategory.Biomacromolecule

        The current operation does not independently determine
        whether the molecular graph represents a protein.

        It relies upon the classification information already
        associated with the IsProtein property of the Molecule object.
        */
        if (molecule.IsProtein)
        {
            categories.Add(ChemicalCategory.Organic);
            categories.Add(ChemicalCategory.Biomacromolecule);
        }

        /*
        Determines whether the molecular structure satisfies the
        implemented structural conditions associated with hydrocarbons.

        The following conditions must both be satisfied:

        (i) The MolecularGraph contains at least one carbon atom.
        (ii) Every atom contained inside the MolecularGraph represents either Carbon or Hydrogen and has a formal charge of zero.

        The Any() method examines whether at least one element
        contained inside a collection satisfies a specified condition.

        The following expression:

        graph.Atoms.Any(atom => atom.Element.Symbol == "C")

        determines whether at least one carbon atom exists inside
        the molecular structure.

        The All() method determines whether every element contained
        inside a collection satisfies a specified condition.

        The following pattern:

        atom.Element.Symbol is "C" or "H"

        determines whether the chemical element symbol associated
        with the current atom is either C or H.

        The additional condition:

        atom.FormalCharge == 0

        requires the formal charge associated with every individual
        atom to be zero.

        This is more restrictive than simply requiring the overall
        molecular charge to be zero because a molecule can contain
        oppositely charged atoms whose formal charges cancel.

        For example:

        Methane satisfies the implemented hydrocarbon conditions.
        Benzene satisfies the implemented hydrocarbon conditions.
        Ethanol does not satisfy the conditions because it contains Oxygen.
        Ammonia does not satisfy the conditions because it contains Nitrogen.
        Molecular Hydrogen does not satisfy the conditions because it contains no Carbon.

        If both conditions are satisfied, ChemicalCategory.Hydrocarbon
        is added to the collection.

        The operation does not independently examine whether the
        molecular graph represents a chemically valid or connected
        hydrocarbon structure.
        */
        if (graph.Atoms.Any(atom => atom.Element.Symbol == "C") &&
            graph.Atoms.All(atom => atom.Element.Symbol is "C" or "H" && atom.FormalCharge == 0))
        {
            categories.Add(ChemicalCategory.Hydrocarbon);
        }

        /*
        Iterates through every Atom object contained inside the
        MolecularGraph.

        Certain chemical functional groups can be identified by
        examining the local bonding environment associated with
        individual atoms.

        The following loop examines oxygen-centered and nitrogen-centered
        structural arrangements associated with certain alcohols,
        acids, and bases.
        */
        foreach (var atom in graph.Atoms)
        {
            /*
            Retrieves the chemical bonds associated with the
            current atom.

            The internal ID of the atom is supplied to the
            GetBondsForAtom() method.

            The resulting collection allows the classification
            rule to examine the number and orders of the chemical
            bonds associated with the current atom.
            */
            var bonds = graph.GetBondsForAtom(atom.Id);

            /*
            Determines whether the current atom satisfies the
            initial structural conditions associated with a
            hydroxyl oxygen atom.

            The following conditions must all be satisfied:

            (i) The chemical element associated with the atom is Oxygen.
            (ii) The formal charge associated with the oxygen atom is zero.
            (iii) Exactly two chemical bonds are associated with the oxygen atom.
            (iv) Both chemical bonds associated with the oxygen atom are single bonds.

            A neutral oxygen atom associated with two single
            covalent bonds is commonly encountered inside several
            organic functional groups.

            Examples include alcohols, ethers, and the hydroxyl
            portion of carboxylic acids.

            Therefore, these initial conditions are not sufficient
            to determine the particular functional group.

            The neighboring atoms must also be examined.
            */
            if (atom.Element.Symbol == "O" && atom.FormalCharge == 0 &&
                bonds.Count == 2 && bonds.All(bond => bond.Order == BondOrder.Single))
            {
                /*
                Retrieves the atoms directly connected to the
                current oxygen atom.

                The resulting collection represents the local
                atomic connectivity associated with the oxygen atom.

                This information will be used to determine whether
                the oxygen atom belongs to a hydroxyl-containing
                structural arrangement.
                */
                var neighbors = graph.GetNeighbors(atom.Id);

                /*
                Determines whether at least one of the atoms
                directly bonded to the oxygen atom is Hydrogen.

                Since the oxygen atom has already been required
                to have exactly two single bonds, identifying a
                neighboring hydrogen atom establishes the presence
                of an O-H bonding arrangement.

                For example, an oxygen atom associated with an
                ether generally has two neighboring carbon atoms
                rather than a neighboring hydrogen atom.

                Such an oxygen atom would not satisfy this condition.

                The presence of an O-H bond is necessary for the
                hydroxyl-based structural conditions implemented
                inside this section.

                However, the remaining neighboring atom must
                still be examined before a classification
                contribution can be made.
                */
                if (neighbors.Any(neighbor => neighbor.Element.Symbol == "H"))
                {
                    /*
                    Filters the neighboring atoms associated with
                    the current oxygen atom to retain only those
                    representing Carbon.

                    The Where() method returns the elements
                    satisfying the supplied filtering condition.

                    The following lambda expression:

                    neighbor => neighbor.Element.Symbol == "C"

                    determines whether a neighboring atom
                    represents Carbon.

                    Since the oxygen atom is already required
                    to have a neighboring hydrogen atom, identifying
                    a neighboring carbon atom establishes a
                    C-O-H structural arrangement.

                    The bonding environment associated with
                    the carbon atom determines which additional
                    structural classification may be contributed.
                    */
                    foreach (var carbon in neighbors.Where(neighbor => neighbor.Element.Symbol == "C"))
                    {
                        /*
                        Retrieves the chemical bonds associated
                        with the carbon atom connected to the
                        hydroxyl oxygen atom.

                        These bonds are examined to distinguish
                        certain alcoholic hydroxyl groups from
                        hydroxyl groups associated with carbonyl
                        carbon atoms.
                        */
                        var carbonBonds = graph.GetBondsForAtom(carbon.Id);

                        /*
                        Determines whether every chemical bond
                        associated with the carbon atom is a
                        single bond.

                        A saturated carbon atom inside an
                        ordinary alcohol is generally connected
                        to its neighboring atoms through
                        single covalent bonds.

                        For example, consider Ethanol.

                        Condensed Structural Formula: CH3CH2OH

                        The carbon atom directly bonded to the
                        hydroxyl oxygen is associated exclusively
                        with single bonds.

                        Consequently, this structural arrangement
                        satisfies the implemented alcohol condition.

                        If the carbon atom has a double, triple,
                        aromatic, or another nonsingle bond,
                        the condition is not satisfied.

                        This helps distinguish alcohols from
                        certain other hydroxyl-containing compounds,
                        including phenols and enols.

                        However, checking that every existing
                        bond is a single bond does not independently
                        establish the complete valency or
                        hybridization state of the carbon atom.

                        If the implemented structural condition
                        is satisfied, ChemicalCategory.Alcohol
                        is added to the collection.
                        */
                        if (carbonBonds.All(bond => bond.Order == BondOrder.Single))
                        {
                            categories.Add(ChemicalCategory.Alcohol);
                        }

                        /*
                        Determines whether the carbon atom
                        connected to the hydroxyl oxygen also
                        has a double bond to another oxygen atom.

                        The HasCarbonyl() method declared below
                        examines the chemical bonds associated
                        with the supplied carbon atom.

                        If a carbon-oxygen double bond is
                        identified, the molecular structure
                        contains the following local arrangement:

                        C(=O)-OH

                        This arrangement is characteristic of
                        a carboxyl group and can also occur
                        in certain related acidic functional groups.

                        For example, consider Ethanoic Acid.

                        Condensed Structural Formula: CH3COOH

                        The carbon atom bonded to the hydroxyl
                        oxygen is also double-bonded to another
                        oxygen atom.

                        Consequently, the structural arrangement
                        satisfies the implemented acid condition.

                        ChemicalCategory.Acid is therefore
                        added to the collection.

                        The operation identifies a potential
                        acidic structural group rather than
                        independently measuring the acidity
                        of the molecule.
                        */
                        if (HasCarbonyl(graph, carbon))
                        {
                            categories.Add(ChemicalCategory.Acid);
                        }
                    }
                }
            }

            /*
            Determines whether the current atom satisfies the
            initial structural conditions associated with certain
            nitrogen-containing basic functional groups.

            The following conditions must all be satisfied:

            (i) The chemical element associated with the atom is Nitrogen.
            (ii) The formal charge associated with the nitrogen atom is zero.
            (iii) Exactly three chemical bonds are associated with the nitrogen atom.
            (iv) Every chemical bond associated with the nitrogen atom is a single bond.

            A neutral nitrogen atom associated with three
            ordinary single covalent bonds commonly possesses
            one lone electron pair in a conventional Lewis
            structural representation.

            This lone electron pair may participate in the
            formation of an additional chemical bond with
            a proton.

            However, the presence of a neutral nitrogen atom
            having three single bonds is not sufficient to
            determine its chemical basicity.

            The neighboring atoms and their bonding environments
            must also be examined.
            */
            if (atom.Element.Symbol == "N" && atom.FormalCharge == 0 && bonds.Count == 3 &&
                bonds.All(bond => bond.Order == BondOrder.Single))
            {
                /*
                Retrieves the atoms directly connected to the
                current nitrogen atom.

                The resulting collection is used to examine
                the local chemical environment associated
                with the nitrogen atom.
                */
                var neighbors = graph.GetNeighbors(atom.Id);

                /*
                Determines whether every neighboring atom
                satisfies at least one of the following conditions:

                (i) The neighboring atom represents Hydrogen.
                (ii) The neighboring atom represents Carbon and every chemical bond associated with that carbon atom is a single bond.

                The All() method requires every neighboring
                atom to satisfy the supplied Boolean expression.

                The logical AND operator has a higher precedence
                than the logical OR operator.

                Therefore, the condition associated with the
                carbon atom's bond orders applies only when
                the neighboring atom represents Carbon.

                Hydrogen atoms satisfy the condition without
                requiring the additional examination of their
                associated chemical bonds.

                For example, consider Methylamine.

                Condensed Structural Formula: CH3NH2

                The nitrogen atom is bonded to two hydrogen
                atoms and one carbon atom.

                Every chemical bond associated with the
                neighboring carbon atom is a single bond.

                Consequently, Methylamine satisfies the
                implemented structural condition.

                Now consider Ethanamide.

                Condensed Structural Formula: CH3CONH2

                The nitrogen atom is bonded to two hydrogen
                atoms and one carbonyl carbon atom.

                Since the carbonyl carbon has a double bond
                to an oxygen atom, it does not satisfy the
                requirement that all its associated chemical
                bonds must be single bonds.

                Consequently, this particular nitrogen-centered
                structural arrangement does not satisfy the
                implemented base condition.

                If every neighboring atom satisfies the
                required conditions, ChemicalCategory.Base
                is added to the collection.

                This operation represents a simplified
                recognition rule for certain amine-like
                basic functional groups.

                It does not independently calculate the
                basicity of the molecular structure or
                determine whether protonation is energetically
                favorable under particular chemical conditions.
                */
                if (neighbors.All(neighbor => neighbor.Element.Symbol == "H" ||
                    neighbor.Element.Symbol == "C" && graph.GetBondsForAtom(neighbor.Id).All(bond => bond.Order == BondOrder.Single)))
                {
                    categories.Add(ChemicalCategory.Base);
                }
            }
        }

        /*
        Determines whether the molecular graph contains a ring
        satisfying the restricted aromatic structural conditions
        implemented inside the HasAromaticRing() method.

        Unlike the preceding functional-group recognition operations,
        which primarily examine the local bonding environment of
        individual atoms, aromatic-ring recognition requires
        examining a cyclic arrangement of connected atoms.

        If HasAromaticRing() returns true, ChemicalCategory.Aromatic
        is added to the collection.

        The operation does not require the molecular structure
        to have previously been classified as a hydrocarbon.

        This allows certain nitrogen-containing aromatic structures,
        such as Pyridine, to satisfy the aromatic classification rule.
        */
        if (HasAromaticRing(graph))
        {
            categories.Add(ChemicalCategory.Aromatic);
        }

        /*
        Constructs and returns the ChemicalClassificationContribution
        associated with the structural classification rule.

        During the preceding operations, the same chemical category
        may have been added to the categories collection multiple times.

        For example, Ethylene Glycol contains two alcoholic
        hydroxyl groups.

        Condensed Structural Formula: HOCH2CH2OH

        Both hydroxyl groups can independently satisfy the implemented
        alcohol recognition condition.

        Consequently, ChemicalCategory.Alcohol may be added to
        the collection more than once.

        However, the classification contribution only needs to
        indicate that the molecular structure belongs to the
        Alcohol category.

        The Distinct() method removes duplicate ChemicalCategory
        values from the resulting sequence.

        For example:

        Original Categories = { Alcohol, Alcohol, Base }

        Distinct Categories = { Alcohol, Base }

        The ToArray() method evaluates the resulting sequence
        and stores the distinct enumeration values inside an array.

        The empty collection expression supplied as the second
        constructor argument indicates that this rule does not
        contribute entries to the second collection associated
        with ChemicalClassificationContribution.

        The returned classification contribution contains the
        categories identified by this particular structural rule
        rather than necessarily representing the complete
        classification of the chemical entity.
        */
        return new(categories.Distinct().ToArray(), []);
    }

    /*
    The following HasCarbonyl method determines whether a supplied
    atom has a double bond to an oxygen atom.

    When the supplied atom represents Carbon, this condition
    corresponds to the presence of a carbonyl group.

    The method receives two parameters:

    (i) graph : The MolecularGraph containing the atoms and chemical bonds associated with the molecular structure.
    (ii) atom : The Atom object whose associated chemical bonds must be examined.

    The return datatype is bool.

    A value of true indicates that at least one double bond
    connecting the supplied atom to an oxygen atom has been found.

    A value of false indicates that no such bond has been found.

    The 'private' access modifier restricts access to this method
    to the StructuralCategoryRule class.

    The 'static' keyword indicates that the method does not require
    an instance of StructuralCategoryRule.

    The information required to perform the operation is supplied
    through the method's parameters.

    Although the method is named HasCarbonyl, it does not
    independently verify that the supplied atom represents Carbon.

    The calling operation inside Evaluate supplies a carbon atom
    that has already been identified through the preceding
    neighboring-atom filtering operation.
    */
    private static bool HasCarbonyl(MolecularGraph graph, Atom atom)
    {
        /*
        Retrieves the chemical bonds associated with the supplied
        atom and determines whether at least one of those bonds
        satisfies the required structural conditions.

        The following conditions must both be satisfied:

        (i) The BondOrder associated with the chemical bond is Double.
        (ii) The atom located at the opposite endpoint of the chemical bond represents Oxygen.

        The OtherEnd() method determines the internal ID of the
        atom located at the opposite endpoint of the current bond.

        The GetAtom() method retrieves the Atom object associated
        with that internal ID.

        The null-conditional operator:

        ?.

        allows the Element property to be accessed only when
        GetAtom() returns a non-null Atom reference.

        If GetAtom() returns null, the element-symbol comparison
        with "O" evaluates to false rather than attempting to
        access a property through a null reference.

        The logical AND operator uses short-circuit evaluation.

        Therefore, the opposite endpoint of a chemical bond
        only needs to be examined when the bond order is Double.

        The Any() method returns true as soon as a chemical
        bond satisfying both conditions has been identified.
        */
        return graph.GetBondsForAtom(atom.Id).Any(bond => bond.Order == BondOrder.Double &&
            graph.GetAtom(OtherEnd(bond, atom.Id))?.Element.Symbol == "O");
    }

    /*
    The following OtherEnd method determines the internal ID
    of the atom located at the opposite endpoint of a chemical bond.

    A Bond object associates two atoms through their internal IDs.

    These internal IDs are represented by the Atom1Id and
    Atom2Id properties associated with the Bond object.

    Chemical connectivity is represented as an undirected
    relationship inside the molecular graph.

    Therefore, when examining a chemical bond from the perspective
    of one of its connected atoms, the classification rule must
    determine which atom is located at the opposite endpoint.

    The method receives two parameters:

    (i) bond : The Bond object connecting two atoms.
    (ii) atomId : The internal ID of one of the atoms connected by the supplied Bond object.

    The return datatype is int because the internal IDs associated
    with atoms are represented using integer values.

    For example, consider a Bond object having the following properties:

    Atom1Id = 3
    Atom2Id = 7

    OtherEnd(bond, 3) returns 7.
    OtherEnd(bond, 7) returns 3.

    The method assumes that the supplied atomId corresponds to
    one of the two endpoints associated with the Bond object.

    It does not independently validate this assumption.
    */
    private static int OtherEnd(Bond bond, int atomId)
    {
        /*
        Uses the conditional operator to determine which endpoint
        of the chemical bond should be returned.

        If Atom1Id is equal to the supplied atomId, Atom2Id is returned.

        Otherwise, Atom1Id is returned.

        This allows the classification algorithm to traverse
        chemical bonds without depending upon the original
        ordering of their endpoint IDs.
        */
        return bond.Atom1Id == atomId ? bond.Atom2Id : bond.Atom1Id;
    }

    /*
    The following HasAromaticRing method searches the supplied
    MolecularGraph for a six-membered cyclic structural arrangement
    satisfying the implemented aromatic-ring conditions.

    The method receives a MolecularGraph object through the
    parameter named graph.

    The return datatype is bool.

    A value of true indicates that at least one ring satisfying
    the implemented structural conditions has been identified.

    A value of false indicates that no such ring has been identified.

    The method first determines which atoms are eligible to
    participate in the candidate ring.

    It then constructs a collection of chemical bonds connecting
    those eligible atoms.

    Finally, a recursive depth-first search with backtracking
    is performed to identify a cyclic path containing exactly
    six distinct atoms.

    The traversal also examines whether the bond orders associated
    with the candidate ring satisfy the required pattern.

    The method returns immediately after identifying the first
    ring satisfying the implemented conditions.

    It does not enumerate every aromatic ring associated with
    the molecular structure.
    */
    private static bool HasAromaticRing(MolecularGraph graph)
    {
        /*
        Determines which atoms are eligible to participate in
        the candidate aromatic ring.

        The following conditions must both be satisfied:

        (i) The formal charge associated with the atom is zero.
        (ii) The chemical element associated with the atom is either Carbon or Nitrogen.

        The Where() method filters the Atom objects according
        to these conditions.

        The Select() method then retrieves the internal ID
        associated with each eligible Atom object.

        The following lambda expression:

        atom => atom.Id

        converts the sequence of eligible Atom objects into
        a sequence of integer atom IDs.

        The ToHashSet() method stores these atom IDs inside
        a HashSet<int> collection.

        A HashSet is a collection that stores unique values
        and provides efficient membership-testing operations.

        The Contains() method associated with a HashSet will
        subsequently be used to determine whether an atom
        connected by a chemical bond is also eligible to
        participate in the candidate ring.

        For example, consider a molecular graph representing Benzene.

        If the carbon atoms have internal IDs ranging from
        1 to 6 and the hydrogen atoms have internal IDs
        ranging from 7 to 12:

        Eligible Atom IDs = { 1, 2, 3, 4, 5, 6 }

        The hydrogen atoms are excluded because they do not
        satisfy the element-selection condition.

        The restriction to formally neutral carbon and nitrogen
        atoms limits the aromatic structures that can be
        recognized by this algorithm.

        Aromatic systems involving other heteroatoms or
        formally charged atoms are not comprehensively handled.
        */
        var eligible = graph.Atoms.Where(atom => atom.FormalCharge == 0 &&
            atom.Element.Symbol is "C" or "N").Select(atom => atom.Id).ToHashSet();

        /*
        Constructs a dictionary containing the chemical bonds
        associated with each eligible atom.

        The datatype of the resulting dictionary is:

        Dictionary<int, Bond[]>

        Each dictionary key represents the internal ID of
        an eligible atom.

        Each dictionary value represents an array containing
        the chemical bonds connecting that atom to other
        eligible atoms.

        The ToDictionary() method receives two lambda expressions.

        The first lambda expression:

        id => id

        determines the dictionary key associated with the
        current eligible atom.

        The second lambda expression retrieves the chemical
        bonds associated with that atom and filters them
        according to the eligibility of their opposite endpoints.

        The following expression:

        OtherEnd(bond, id)

        determines the internal ID of the atom located at
        the opposite endpoint of the chemical bond.

        The Contains() method determines whether that atom
        is contained inside the eligible HashSet.

        Only chemical bonds connecting two eligible atoms
        are retained inside the resulting dictionary.

        The ToArray() method stores the filtered chemical
        bonds inside an array.

        This dictionary represents an adjacency structure
        associated with the eligible portion of the
        original molecular graph.

        An adjacency structure allows the graph-traversal
        algorithm to retrieve the edges associated with
        a particular vertex directly.

        For example, if an eligible carbon atom is bonded
        to two other eligible carbon atoms and one hydrogen
        atom, only the two carbon-carbon bonds are retained
        inside its corresponding dictionary entry.

        The original MolecularGraph is not modified by
        constructing this filtered adjacency structure.
        */
        var edges = eligible.ToDictionary(id => id, id => graph.GetBondsForAtom(id)
            .Where(bond => eligible.Contains(OtherEnd(bond, id))).ToArray());

        /*
        Iterates through the internal IDs of the eligible atoms.

        Each eligible atom is considered as a potential starting
        vertex for the recursive ring-search operation.

        The variable named start represents the internal ID
        of the atom from which a particular candidate ring
        traversal begins.
        */
        foreach (var start in eligible)
        {
            /*
            Iterates through the eligible chemical bonds
            associated with the current starting atom.

            Each chemical bond represents a possible initial
            direction for the candidate ring traversal.

            The variable named first represents the first
            chemical bond selected for the current traversal.
            */
            foreach (var first in edges[start])
            {
                /*
                Determines the internal ID of the atom
                located at the opposite endpoint of the
                first chemical bond.

                This atom becomes the second vertex
                belonging to the candidate ring path.
                */
                var next = OtherEnd(first, start);

                /*
                Determines whether the initial chemical bond
                satisfies the conditions required to begin
                the recursive ring traversal.

                The following conditions must all be satisfied:

                (i) The internal ID of the second atom must be greater than the internal ID of the starting atom.
                (ii) The first chemical bond must have a BondOrder of Single, Double, or Aromatic.
                (iii) The recursive Walk() function must identify a valid continuation that closes a six-membered ring.

                The condition:

                next > start

                restricts the traversal to atoms whose internal
                IDs are greater than the starting atom's ID.

                The same restriction is applied to subsequent
                atoms during the recursive traversal.

                Consequently, the starting atom must have the
                smallest internal ID among the atoms belonging
                to a successfully identified candidate ring.

                This reduces redundant searches that would
                otherwise examine the same ring repeatedly
                from different starting atoms.

                It does not completely eliminate redundant
                searches because the same ring may still
                be investigated in opposite directions.

                The following pattern:

                first.Order is BondOrder.Single or BondOrder.Double or BondOrder.Aromatic

                restricts the initial bond order to one of
                the three supported bond-order values.

                The recursive Walk() function receives five arguments:

                (i) start : The internal ID of the starting atom.
                (ii) next : The internal ID of the second atom and the initial current vertex.
                (iii) first.Order : The bond order associated with the first chemical bond of the candidate ring.
                (iv) first.Order : The bond order associated with the most recently traversed chemical bond.
                (v) [start, next] : The initial collection of atom IDs belonging to the candidate ring path.

                The collection expression:

                [start, next]

                is converted into a HashSet<int> according
                to the datatype of the corresponding Walk()
                parameter.

                The collection initially contains the two
                distinct atom IDs associated with the first
                chemical bond.

                If Walk() returns true, a ring satisfying
                the implemented conditions has been identified.

                HasAromaticRing() therefore immediately
                returns true without investigating the
                remaining eligible atoms and chemical bonds.
                */
                if (next > start && (first.Order is BondOrder.Single or BondOrder.Double or BondOrder.Aromatic) &&
                    Walk(start, next, first.Order, first.Order, [start, next]))
                {
                    return true;
                }
            }
        }

        /*
        Returns false if every eligible starting atom and
        its possible initial chemical bonds have been
        examined without identifying a ring satisfying
        the implemented structural conditions.

        A false result does not necessarily mean that
        the molecular structure is chemically nonaromatic.

        It only indicates that the restricted structural
        pattern implemented by this method was not found.
        */
        return false;

        /*
        The following Walk function performs the recursive
        depth-first traversal of the eligible molecular graph.

        Walk is a local function because it is declared
        inside the HasAromaticRing() method.

        A local function can access variables belonging to
        its enclosing method.

        Therefore, Walk can directly access the edges
        dictionary constructed earlier inside HasAromaticRing().

        Although the function is declared after the return
        false statement, its declaration is not an executable
        statement that must be reached sequentially.

        The local function can be invoked by the preceding
        ring-search operations.

        The function receives five parameters:

        (i) start : The internal ID of the atom from which the candidate ring traversal began.
        (ii) current : The internal ID of the atom currently being examined.
        (iii) first : The BondOrder associated with the first chemical bond of the candidate ring.
        (iv) previous : The BondOrder associated with the most recently traversed chemical bond.
        (v) path : A HashSet<int> containing the internal IDs of the atoms belonging to the current candidate ring.

        The return datatype is bool.

        A value of true indicates that the current traversal
        has identified a valid six-membered cyclic path.

        A value of false indicates that no valid continuation
        was identified from the current traversal state.

        The first and previous bond orders are maintained
        separately because they perform different functions.

        The previous bond order determines which bond orders
        are permitted during the next traversal operation.

        The first bond order is required when examining
        whether the final bond closing the ring satisfies
        the required cyclic bond-order pattern.

        The path collection is shared between recursive
        function calls.

        Atom IDs are added when a new vertex is visited
        and removed when the algorithm backtracks from
        an unsuccessful traversal.
        */
        bool Walk(int start, int current, BondOrder first, BondOrder previous, HashSet<int> path)
        {
            /*
            Iterates through the eligible chemical bonds
            associated with the current atom.

            Each chemical bond represents a possible
            continuation of the candidate ring path.

            The traversal examines the bond order and
            opposite endpoint associated with each bond
            before deciding whether that bond can be used
            to continue or close the candidate ring.
            */
            foreach (var edge in edges[current])
            {
                /*
                Determines the internal ID of the atom
                located at the opposite endpoint of the
                chemical bond currently being examined.

                This atom represents the next possible
                vertex belonging to the candidate ring.
                */
                var next = OtherEnd(edge, current);

                /*
                Determines whether the bond order associated
                with the current chemical bond satisfies
                the required continuation pattern.

                The following switch expression examines
                the bond order associated with the most
                recently traversed chemical bond.

                The implemented bond-order conditions are:

                (i) If the previous bond is a single bond, the current bond must be a double bond.
                (ii) If the previous bond is a double bond, the current bond must be a single bond.
                (iii) If the previous bond is an aromatic bond, the current bond must also be an aromatic bond.

                For example, a candidate ring beginning
                with a single bond must continue using
                the following bond-order sequence:

                Single, Double, Single, Double, Single, Double

                A candidate ring beginning with a double
                bond must continue using the following
                bond-order sequence:

                Double, Single, Double, Single, Double, Single

                A candidate ring beginning with an aromatic
                bond must continue using the following
                bond-order sequence:

                Aromatic, Aromatic, Aromatic, Aromatic, Aromatic, Aromatic

                The first two sequences correspond to
                alternating single and double bonds commonly
                encountered in Kekule representations of
                six-membered aromatic rings.

                The third sequence corresponds to a molecular
                graph whose ring bonds have already been
                explicitly classified as aromatic.

                The underscore represents the discard
                pattern associated with the switch expression.

                Although the discard pattern technically
                matches any previous bond order not handled
                by the preceding switch arms, the initial
                traversal conditions and recursive continuation
                conditions restrict the reachable previous
                bond orders to Single, Double, and Aromatic.

                The resulting Boolean value is stored inside
                the variable named alternates.
                */
                bool alternates = previous switch
                {
                    BondOrder.Single => edge.Order == BondOrder.Double,
                    BondOrder.Double => edge.Order == BondOrder.Single,
                    _ => edge.Order == BondOrder.Aromatic
                };

                /*
                Determines whether the current chemical bond
                satisfies the required continuation pattern.

                If alternates is false, the current bond
                cannot be used to continue the candidate
                aromatic ring.

                The continue statement skips the remaining
                operations associated with the current bond
                and allows the algorithm to investigate
                another eligible bond connected to the
                current atom.
                */
                if (!alternates)
                {
                    continue;
                }

                /*
                Determines whether the current chemical bond
                successfully closes the candidate ring.

                The following conditions must all be satisfied:

                (i) The atom located at the opposite endpoint of the current bond is the original starting atom.
                (ii) The current candidate path contains exactly six distinct atom IDs.
                (iii) The closing bond has a different bond order from the first bond, or the first bond is explicitly aromatic.

                The first condition establishes that the
                traversal has returned to its original
                starting vertex.

                The second condition restricts the detected
                cyclic structure to a six-membered ring.

                Since path is a HashSet<int>, its Count
                property represents the number of distinct
                atom IDs contained inside the candidate path.

                The third condition ensures that the
                required bond-order pattern remains
                consistent across the point at which
                the ring closes.

                For example, consider a six-membered
                ring whose first bond is a single bond.

                The closing bond must be a double bond
                to maintain the alternating single-double
                pattern across the complete cyclic structure.

                If the first bond is a double bond,
                the closing bond must be a single bond.

                However, if the first bond is explicitly
                aromatic, the closing bond is also
                permitted to be aromatic.

                The preceding alternates condition already
                ensures that the current bond is consistent
                with the most recently traversed bond.

                Under the implemented six-membered traversal
                conditions, the final comparison with the
                first bond also explicitly expresses the
                requirement for cyclic bond-order consistency.

                For example, consider the following
                candidate ring path:

                Candidate Atom IDs = { 1, 2, 3, 4, 5, 6 }

                If the current atom is atom 6 and an
                eligible chemical bond connects atom 6
                back to atom 1, the candidate path can
                form a closed six-membered ring.

                If the bond-order conditions are also
                satisfied, the function returns true.
                */
                if (next == start && path.Count == 6 && (edge.Order != first || first == BondOrder.Aromatic))
                {
                    return true;
                }

                /*
                Determines whether the atom located at the
                opposite endpoint of the current chemical
                bond can be added to the candidate ring path.

                The following conditions must all be satisfied:

                (i) The internal ID of the next atom must be greater than the internal ID of the starting atom.
                (ii) The current candidate path must contain fewer than six distinct atoms.
                (iii) The next atom must not already belong to the current candidate path.

                The condition:

                next > start

                ensures that the starting atom remains
                the atom having the smallest internal
                ID inside the candidate ring.

                The condition:

                path.Count < 6

                prevents the recursive traversal from
                adding more than six distinct atoms
                to the candidate ring.

                Once the path contains six atoms,
                the traversal can only succeed by
                identifying an appropriate bond back
                to the starting atom.

                The following expression:

                path.Add(next)

                attempts to add the next atom's internal
                ID to the HashSet.

                Unlike the Add() method associated with
                a List, the Add() method associated with
                a HashSet returns a Boolean value.

                It returns true if the supplied value
                was not already contained inside the
                collection and was successfully added.

                It returns false if the collection
                already contains the supplied value.

                Consequently, the Add() operation performs
                two functions:

                (i) Determines whether the next atom has already been visited inside the current candidate path.
                (ii) Adds the next atom to the candidate path if it has not already been visited.

                This prevents repeated vertices from being
                included inside the candidate ring.

                The logical AND operators use short-circuit
                evaluation.

                Therefore, path.Add(next) is only executed
                if the atom-ID restriction and path-length
                restriction have both been satisfied.
                */
                if (next > start && path.Count < 6 && path.Add(next))
                {
                    /*
                    Recursively invokes the Walk function
                    to investigate the newly extended
                    candidate ring path.

                    The original starting atom remains
                    unchanged.

                    The next atom becomes the current
                    atom associated with the recursive
                    function call.

                    The bond order associated with the
                    first chemical bond remains unchanged.

                    The bond order associated with the
                    current chemical bond becomes the
                    previous bond order for the next
                    traversal operation.

                    The same path collection is supplied
                    to the recursive function call.

                    For example, consider a candidate
                    path containing the following atom IDs:

                    Current Path = { 1, 2, 3 }

                    If atom 4 satisfies the continuation
                    conditions, its ID is added to the
                    collection.

                    Extended Path = { 1, 2, 3, 4 }

                    The recursive function then examines
                    the eligible chemical bonds associated
                    with atom 4.

                    If the recursive function identifies
                    a valid six-membered ring, it returns
                    true.

                    The current function also returns
                    true, allowing the successful result
                    to propagate through the preceding
                    recursive function calls.
                    */
                    if (Walk(start, next, first, edge.Order, path))
                    {
                        return true;
                    }

                    /*
                    Removes the most recently added atom
                    from the candidate path if the
                    recursive traversal did not identify
                    a valid six-membered ring.

                    This operation represents the
                    backtracking portion of the
                    depth-first search algorithm.

                    For example, suppose the candidate
                    path was extended as follows:

                    Extended Path = { 1, 2, 3, 4 }

                    If investigating atom 4 does not
                    produce a valid continuation, its
                    internal ID is removed.

                    Restored Path = { 1, 2, 3 }

                    Restoring the preceding traversal
                    state allows the algorithm to
                    investigate alternative chemical
                    bonds associated with atom 3.

                    Without this removal operation,
                    atoms belonging to unsuccessful
                    traversal paths would remain inside
                    the HashSet.

                    Those atoms could then be incorrectly
                    treated as already visited during
                    subsequent candidate-ring searches.

                    The Remove() operation ensures that
                    the path collection represents only
                    the atoms belonging to the current
                    recursive traversal.
                    */
                    path.Remove(next);
                }
            }

            /*
            Returns false if every eligible chemical bond
            associated with the current atom has been
            examined without identifying a valid
            continuation or closure of the candidate ring.

            This result allows the preceding recursive
            function call to backtrack and investigate
            another possible traversal path.

            If the unsuccessful result propagates back
            to the initial function call, HasAromaticRing()
            continues investigating the remaining possible
            starting atoms and initial chemical bonds.
            */
            return false;
        }
    }
}