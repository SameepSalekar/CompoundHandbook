
/*
MolecularGraphValidator provides the validation functionality required to examine
a MolecularGraph before it is used by other components of the Compound Handbook.

A MolecularGraph represents the structural connectivity of atoms within a molecule.

From the perspective of graph theory, each Atom represents a vertex or node,
while each Bond represents an edge connecting two vertices.

The MolecularGraph contains two primary collections called Atoms and Bonds.

Each Atom contains an Id that identifies the atom within the molecular graph.
Each Bond contains an Id, Atom1Id, Atom2Id, and Order.

Atom1Id and Atom2Id identify the atoms connected by the bond, while Order
describes the type of chemical bond connecting those atoms.

However, the existence of a MolecularGraph object does not necessarily mean
that the structural information stored inside it is consistent or valid.

For example, two atoms may have identical identifiers, a bond may reference
an atom that does not exist, or a bond may connect an atom to itself.

A molecular graph may also contain duplicate bonds, unsupported bond-order
values, or atoms that belong to disconnected components.

These problems can cause incorrect results when other components attempt
to generate chemical structures, analyze molecular connectivity, or perform
operations that depend on the relationships between atoms.

MolecularGraphValidator is responsible for detecting these structural problems
before the MolecularGraph is used for further processing.

The validator performs the following checks:
(i)    Whether the supplied MolecularGraph object exists.
(ii)   Whether the Atoms collection exists and contains at least one atom.
(iii)  Whether every Atom object exists and references an Element.
(iv)   Whether two or more atoms contain the same Id.
(v)    Whether the Bonds collection exists.
(vi)   Whether every Bond object exists.
(vii)  Whether every bond endpoint references an existing atom.
(viii) Whether a bond connects an atom to itself.
(ix)   Whether multiple bonds connect the same pair of atoms.
(x)    Whether each BondOrder value is defined by the BondOrder enumeration.
(xi)   Whether all atoms belong to the same connected molecular graph.

Each problem discovered during validation is represented by a ValidationIssue.

A ValidationIssue contains information describing the problem, including its
ValidationCode, ValidationSeverity, Message, and Location.

The validator uses the existing ValidationCode values to distinguish between
missing information, duplicate atom identifiers, unknown bond endpoints,
self-bonds, duplicate bonds, invalid bond orders, and disconnected graphs.

These structural problems are assigned ValidationSeverity.Error because they
prevent the MolecularGraph from satisfying the requirements of the current
molecular-graph representation.

The validator collects the discovered issues and returns a ValidationResult
containing the overall IsValid state and the collection of validation issues.

MolecularGraphValidator does not modify the MolecularGraph being examined.

It also does not determine whether every atom satisfies chemical valence rules,
whether formal charges are chemically appropriate, or whether a Lewis structure
is chemically valid.

Those responsibilities belong to specialized validation components such as
IAtomChemistryValidator, IFormalChargeValidator, IValenceRule, and
ILewisStructureValidator.

Keeping these responsibilities separate allows MolecularGraphValidator to
focus on the structural integrity and connectivity of molecular graphs.
*/

/*
MolecularGraphValidator is declared as a sealed class that implements
IMolecularGraphValidator.

The sealed keyword prevents another class from inheriting from this class.

IMolecularGraphValidator is an interface that defines the validation operation
without specifying how that operation must be implemented.

By implementing IMolecularGraphValidator, this class agrees to provide the
Validate(MolecularGraph graph) method required by the interface.

The Validate method returns a ValidationResult object.

This implementation uses several generic collection types supplied by .NET.

List<ValidationIssue> stores the problems discovered during validation.
The Add(...) method inserts a new ValidationIssue into this collection.

HashSet<int> stores the unique identifiers associated with atoms.

A HashSet<T> is a collection that does not permit duplicate values.
Its Add(...) method returns true when an item is successfully inserted
and false when the item already exists.

This behavior allows the validator to detect duplicate atom identifiers.

HashSet<(int, int)> stores pairs of atom identifiers representing bonds.

Each pair is normalized by placing the smaller atom identifier first.
Consequently, a bond between atoms 2 and 5 is represented by (2, 5),
regardless of the order in which the endpoints appear in the Bond object.

This allows duplicate bonds to be detected without treating the direction
of the stored endpoints as significant.

The implementation also uses Queue<int> to perform breadth-first traversal.

A Queue<T> follows the first-in, first-out principle. Enqueue(...) inserts
an item at the end of the queue, while Dequeue() removes the item at the front.

Breadth-first traversal begins with one atom and repeatedly examines its
neighbors until every reachable atom has been visited.

If some atoms cannot be reached, the molecular graph contains disconnected
components.

The implementation uses foreach loops, conditional statements, HashSet
membership checks, and LINQ operations to examine the molecular graph.

Enum.IsDefined(...) is used to verify that each stored BondOrder value
corresponds to a defined member of the BondOrder enumeration.

Finally, LINQ's Any(...) method determines whether the collected issues
contain at least one ValidationSeverity.Error.

If an Error-level issue exists, IsValid is false. Otherwise, IsValid is true.

The validator reports the structural problems it discovers without changing
the supplied atoms, bonds, or molecular graph.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using CompoundHandbook.Domain;

namespace CompoundHandbook.Validation
{
    /*
    MolecularGraphValidator is the concrete implementation of
    IMolecularGraphValidator.

    It examines the atoms, bonds, and connectivity of a MolecularGraph
    and returns a ValidationResult describing any structural problems.
    */
    public sealed class MolecularGraphValidator : IMolecularGraphValidator
    {
        /*
        Validate examines the supplied MolecularGraph and determines whether
        its structural information satisfies the current validation rules.

        The graph parameter represents the MolecularGraph being examined.

        The method returns a ValidationResult containing the overall validation
        state and the collection of ValidationIssue objects.
        */
        public ValidationResult Validate(MolecularGraph graph)
        {
            /*
            Create a List that will store every ValidationIssue discovered
            while examining the supplied MolecularGraph.

            The collection is initially empty because no validation checks
            have been performed yet.
            */
            List<ValidationIssue> issues = new();

            /*
            Before accessing any properties, verify that the supplied
            MolecularGraph object actually exists.

            The 'is null' expression checks whether graph refers to
            a null object rather than an existing MolecularGraph instance.

            Without this check, accessing graph.Atoms or graph.Bonds
            could produce a NullReferenceException.
            */
            if (graph is null)
            {
                /*
                Create a ValidationIssue indicating that the required
                MolecularGraph object was not supplied.

                MissingRequiredValue describes the problem and Error
                indicates that validation cannot succeed.

                The final argument identifies the location of the problem.
                */
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "A molecular graph is required.", "MolecularGraph"));

                /*
                Since the MolecularGraph object does not exist, its atoms
                and bonds cannot be examined.

                Return an invalid ValidationResult containing the issue
                that was just recorded.
                */
                return new ValidationResult(false, issues);
            }

            /*
            Atoms contains the collection of Atom objects associated
            with the MolecularGraph.

            The current MolecularGraph implementation creates this
            collection internally, so it should normally exist.

            Nevertheless, checking for null provides protection against
            invalid object states or future changes to the graph model.
            */
            if (graph.Atoms is null)
            {
                // Record an Error because the molecular graph has no atom collection.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The molecular graph must contain an atom collection.", "MolecularGraph.Atoms"));

                /*
                Since the Atoms collection is unavailable, attempting
                to access Count or iterate through the collection
                would be unsafe.

                Return the invalid ValidationResult immediately.
                */
                return new ValidationResult(false, issues);
            }

            /*
            A molecular graph cannot describe an atomic structure
            if its Atoms collection contains no entries.

            The Count property returns the number of Atom objects
            stored in the collection.

            Under the current validation rules, at least one Atom
            must be present.
            */
            if (graph.Atoms.Count == 0)
            {
                // Record an Error because the molecular graph contains no atoms.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The molecular graph must contain at least one atom.", "MolecularGraph.Atoms"));
            }

            /*
            Bonds contains the collection of Bond objects describing
            connections between atoms.

            The collection itself must exist, although it may be empty
            when the molecular graph contains only one atom.

            An isolated atom does not require a Bond to another atom.

            As with Atoms, the current MolecularGraph implementation
            creates the Bonds collection internally.
            */
            if (graph.Bonds is null)
            {
                // Record an Error because the molecular graph has no bond collection.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The molecular graph must contain a bond collection.", "MolecularGraph.Bonds"));

                /*
                Since the Bonds collection is unavailable, the validator
                cannot safely examine the graph's connectivity.

                Return an invalid ValidationResult immediately.
                */
                return new ValidationResult(false, issues);
            }

            /*
            Create a HashSet<int> to store the unique Id values
            associated with the atoms in the MolecularGraph.

            HashSet<T> automatically prevents duplicate entries.

            This allows duplicate atom identifiers to be detected
            while building the collection of known atom identifiers.
            */
            HashSet<int> atomIds = new();

            /*
            atomIndex tracks the position of each Atom inside
            the Atoms collection.

            This index is used to identify the location of a
            validation problem involving a particular atom.
            */
            int atomIndex = 0;

            /*
            Examine every Atom stored in the MolecularGraph.

            During each iteration, atom refers to the current
            Atom object being inspected.
            */
            foreach (Atom atom in graph.Atoms)
            {
                /*
                Verify that the current Atom reference is not null.

                Although the collection is intended to contain Atom
                objects, an invalid collection may contain a null entry.

                Accessing properties of a null Atom would produce
                a NullReferenceException.
                */
                if (atom is null)
                {
                    // Record the position of the missing Atom.
                    issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "An atom entry is missing.", $"MolecularGraph.Atoms[{atomIndex}]"));

                    /*
                    Increment the index and continue to the next Atom.

                    The continue statement skips the remaining checks
                    because there is no Atom object to inspect.
                    */
                    atomIndex++;
                    continue;
                }

                /*
                Attempt to insert the current Atom.Id into atomIds.

                HashSet<int>.Add(...) returns true when the identifier
                was not previously stored.

                If Add(...) returns false, another Atom with the
                same Id has already been encountered.

                Duplicate identifiers make it impossible to distinguish
                the affected atoms reliably when resolving bond endpoints.
                */
                if (!atomIds.Add(atom.Id))
                {
                    // Record an Error because the Atom Id is duplicated.
                    issues.Add(new ValidationIssue(ValidationCode.DuplicateAtomId, ValidationSeverity.Error, $"Atom Id {atom.Id} appears more than once in the molecular graph.", $"MolecularGraph.Atoms[{atomIndex}].Id"));
                }

                /*
                Every Atom must reference the Element it represents.

                For example, an Atom representing oxygen must have
                an associated Element describing oxygen.

                If Element is null, other components cannot reliably
                determine the chemical identity of the atom.
                */
                if (atom.Element is null)
                {
                    // Record an Error because the Atom has no associated Element.
                    issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "An atom must reference an element.", $"MolecularGraph.Atoms[{atomIndex}].Element"));
                }

                // Increment the index before examining the next Atom.
                atomIndex++;
            }

            /*
            Create a HashSet containing pairs of atom identifiers.

            Each pair represents a connection between two atoms.

            A tuple containing two integers is written as (int, int).

            For duplicate-bond detection, the smaller atom identifier
            is always placed first and the larger identifier second.

            This ensures that connections (2, 5) and (5, 2) are
            recognized as the same pair of atoms.
            */
            HashSet<(int, int)> bondPairs = new();

            /*
            bondIndex tracks the position of each Bond inside
            the Bonds collection.

            This index allows validation messages to identify
            the particular Bond responsible for a problem.
            */
            int bondIndex = 0;

            /*
            Examine every Bond stored in the MolecularGraph.

            During each iteration, bond refers to the current
            Bond object being inspected.
            */
            foreach (Bond bond in graph.Bonds)
            {
                /*
                Verify that the current Bond reference is not null.

                An invalid collection may contain a null Bond entry.

                Accessing properties of a null Bond would produce
                a NullReferenceException.
                */
                if (bond is null)
                {
                    // Record the position of the missing Bond.
                    issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "A bond entry is missing.", $"MolecularGraph.Bonds[{bondIndex}]"));

                    /*
                    Increment the index and skip the remaining checks
                    for this Bond because the object does not exist.
                    */
                    bondIndex++;
                    continue;
                }

                /*
                Determine whether the first endpoint of the Bond
                references an Atom that exists in the graph.

                HashSet<int>.Contains(...) returns true when the
                supplied identifier is present in atomIds.
                */
                bool atom1Exists = atomIds.Contains(bond.Atom1Id);

                /*
                Perform the same membership check for the second
                endpoint of the Bond.
                */
                bool atom2Exists = atomIds.Contains(bond.Atom2Id);

                /*
                Every Bond must reference existing atoms.

                If Atom1Id does not correspond to an Atom in the
                graph, the first endpoint is invalid.
                */
                if (!atom1Exists)
                {
                    // Record an Error identifying the unknown first endpoint.
                    issues.Add(new ValidationIssue(ValidationCode.UnknownBondEndpoint, ValidationSeverity.Error, $"Bond {bond.Id} references unknown Atom Id {bond.Atom1Id}.", $"MolecularGraph.Bonds[{bondIndex}].Atom1Id"));
                }

                /*
                Apply the same endpoint validation to Atom2Id.

                An unknown second endpoint means that the Bond
                references an Atom that is not present in the graph.
                */
                if (!atom2Exists)
                {
                    // Record an Error identifying the unknown second endpoint.
                    issues.Add(new ValidationIssue(ValidationCode.UnknownBondEndpoint, ValidationSeverity.Error, $"Bond {bond.Id} references unknown Atom Id {bond.Atom2Id}.", $"MolecularGraph.Bonds[{bondIndex}].Atom2Id"));
                }

                /*
                A Bond should connect two different atoms.

                If Atom1Id and Atom2Id contain the same value,
                the Bond connects an atom to itself.

                Such a connection is called a self-bond and is
                not permitted by the current MolecularGraph model.
                */
                if (bond.Atom1Id == bond.Atom2Id)
                {
                    // Record an Error because the Bond connects an atom to itself.
                    issues.Add(new ValidationIssue(ValidationCode.SelfBond, ValidationSeverity.Error, $"Bond {bond.Id} connects Atom Id {bond.Atom1Id} to itself.", $"MolecularGraph.Bonds[{bondIndex}]"));
                }

                /*
                Bond.Order stores a value from the BondOrder enumeration.

                An enumeration defines a collection of named constants,
                but a variable of an enum type can still contain an
                integer value that was not explicitly defined.

                For example, a program could assign (BondOrder)100
                even when 100 is not a supported bond-order value.

                Enum.IsDefined(...) determines whether the stored value
                corresponds to a defined member of the enumeration.
                */
                if (!Enum.IsDefined(typeof(BondOrder), bond.Order))
                {
                    // Record an Error because the Bond contains an unsupported bond-order value.
                    issues.Add(new ValidationIssue(ValidationCode.InvalidBondOrder, ValidationSeverity.Error, $"Bond {bond.Id} contains an unsupported bond-order value.", $"MolecularGraph.Bonds[{bondIndex}].Order"));
                }

                /*
                Duplicate-bond detection is meaningful when both
                endpoints exist and the Bond is not a self-bond.

                Bonds with unknown endpoints or identical endpoints
                have already been reported as structurally invalid.

                The && operator requires every condition to be true
                before the following block is executed.
                */
                if (atom1Exists && atom2Exists && bond.Atom1Id != bond.Atom2Id)
                {
                    /*
                    Normalize the order of the bond endpoints.

                    Math.Min(...) returns the smaller Atom Id,
                    while Math.Max(...) returns the larger Atom Id.

                    This ensures that a bond connecting atoms 3 and 7
                    is represented by (3, 7), regardless of the order
                    in which the endpoints were originally stored.
                    */
                    int firstAtomId = Math.Min(bond.Atom1Id, bond.Atom2Id);
                    int secondAtomId = Math.Max(bond.Atom1Id, bond.Atom2Id);

                    /*
                    Create a tuple containing the normalized endpoints.

                    The tuple represents an unordered connection
                    between two atoms for duplicate-bond detection.
                    */
                    (int, int) bondPair = (firstAtomId, secondAtomId);

                    /*
                    Attempt to insert the normalized pair into bondPairs.

                    If Add(...) returns false, the same pair of atoms
                    has already been connected by another Bond.

                    The current MolecularGraph representation does not
                    permit multiple separate Bond objects between the
                    same pair of atoms.
                    */
                    if (!bondPairs.Add(bondPair))
                    {
                        // Record an Error because another Bond connects the same pair of atoms.
                        issues.Add(new ValidationIssue(ValidationCode.DuplicateBond, ValidationSeverity.Error, $"More than one bond connects Atom Id {firstAtomId} and Atom Id {secondAtomId}.", $"MolecularGraph.Bonds[{bondIndex}]"));
                    }
                }

                // Increment the index before examining the next Bond.
                bondIndex++;
            }

            /*
            After examining the individual atoms and bonds, determine
            whether the molecular graph is connected.

            A connected graph is one in which every vertex can be
            reached from every other vertex by following edges.

            In this application, that means every atom must be
            reachable through the graph's bonds.

            Connectivity needs to be examined only when more than
            one unique Atom Id exists.

            A graph containing exactly one atom is connected
            by definition.
            */
            if (atomIds.Count > 1)
            {
                /*
                Create a HashSet that will store the identifiers
                of atoms reached during graph traversal.

                Since HashSet<T> does not allow duplicate entries,
                an atom will not be visited repeatedly after
                its identifier has been recorded.
                */
                HashSet<int> visitedAtomIds = new();

                /*
                Create a Queue that will store atoms waiting
                to be examined.

                The queue is used to perform breadth-first traversal,
                which explores neighboring atoms before proceeding
                to atoms farther away from the starting point.
                */
                Queue<int> atomsToVisit = new();

                /*
                Select one existing Atom Id as the starting point.

                LINQ's First() method returns the first element
                from the collection.

                This operation is safe because atomIds.Count
                is greater than one.
                */
                int startingAtomId = atomIds.First();

                /*
                Mark the starting atom as visited.

                Then insert its identifier into the queue so
                that its neighboring atoms can be examined.
                */
                visitedAtomIds.Add(startingAtomId);
                atomsToVisit.Enqueue(startingAtomId);

                /*
                Continue traversing the graph while the queue
                contains atoms waiting to be processed.

                The Count property indicates how many identifiers
                remain in the queue.
                */
                while (atomsToVisit.Count > 0)
                {
                    /*
                    Remove the next Atom Id from the front
                    of the queue.

                    Queue<T>.Dequeue() removes and returns the
                    oldest item currently stored in the queue.
                    */
                    int currentAtomId = atomsToVisit.Dequeue();

                    /*
                    Examine the Bonds collection to find connections
                    involving the current atom.

                    Only bonds whose endpoints both exist and are
                    different are used for connectivity traversal.

                    Other bond-validation errors are reported
                    separately by the earlier checks.
                    */
                    foreach (Bond bond in graph.Bonds)
                    {
                        /*
                        Skip a null Bond entry.

                        Such entries have already been reported
                        during the individual bond-validation stage.
                        */
                        if (bond is null)
                        {
                            continue;
                        }

                        /*
                        Verify that both endpoints exist in the graph.

                        The ! operator reverses the result returned
                        by Contains(...).

                        The || operator returns true when at least
                        one endpoint is missing.

                        Bonds referencing unknown atoms must not
                        contribute to graph connectivity.
                        */
                        if (!atomIds.Contains(bond.Atom1Id) || !atomIds.Contains(bond.Atom2Id))
                        {
                            continue;
                        }

                        /*
                        Skip bonds whose endpoints are identical.

                        A self-bond does not connect two different
                        atoms and therefore cannot establish
                        connectivity between separate vertices.
                        */
                        if (bond.Atom1Id == bond.Atom2Id)
                        {
                            continue;
                        }

                        /*
                        neighborAtomId will store the identifier
                        of the atom connected to currentAtomId.

                        The following conditions determine which
                        endpoint of the Bond represents the neighbor.
                        */
                        int neighborAtomId;

                        /*
                        If the first endpoint is the current atom,
                        the second endpoint is its neighbor.
                        */
                        if (bond.Atom1Id == currentAtomId)
                        {
                            neighborAtomId = bond.Atom2Id;
                        }
                        /*
                        If the second endpoint is the current atom,
                        the first endpoint is its neighbor.
                        */
                        else if (bond.Atom2Id == currentAtomId)
                        {
                            neighborAtomId = bond.Atom1Id;
                        }
                        else
                        {
                            /*
                            This Bond does not involve the current atom.

                            Skip it and examine the next Bond
                            in the collection.
                            */
                            continue;
                        }

                        /*
                        Attempt to add the neighboring atom to
                        visitedAtomIds.

                        HashSet<int>.Add(...) returns true only when
                        the identifier was not previously stored.

                        A newly discovered atom is inserted into
                        atomsToVisit so that its own neighbors
                        can be examined later.

                        Already visited atoms are not inserted again,
                        preventing repeated traversal of the same atoms.
                        */
                        if (visitedAtomIds.Add(neighborAtomId))
                        {
                            atomsToVisit.Enqueue(neighborAtomId);
                        }
                    }
                }

                /*
                After breadth-first traversal finishes, compare
                the number of visited atoms with the total number
                of unique atoms in the molecular graph.

                If these counts differ, at least one atom could
                not be reached from the starting atom.

                This means the graph contains disconnected components
                and does not satisfy the current connectivity rule.
                */
                if (visitedAtomIds.Count != atomIds.Count)
                {
                    // Record an Error because the molecular graph contains disconnected atoms.
                    issues.Add(new ValidationIssue(ValidationCode.DisconnectedGraph, ValidationSeverity.Error, "The molecular graph contains atoms that are not connected to the same molecular structure.", "MolecularGraph"));
                }
            }

            /*
            After examining the MolecularGraph, determine whether
            any Error-level ValidationIssue was discovered.

            LINQ's Any(...) method returns true when at least one
            item satisfies the supplied condition.

            The lambda expression examines the Severity property
            of each ValidationIssue.

            The == operator compares the issue's Severity with
            ValidationSeverity.Error.

            The ! operator reverses the Boolean result.

            Therefore, isValid becomes true only when the issues
            collection contains no Error-level ValidationIssue.
            */
            bool isValid = !issues.Any(issue => issue.Severity == ValidationSeverity.Error);

            /*
            Create the final ValidationResult using the computed
            isValid value and the complete collection of issues.

            The caller can inspect IsValid to determine whether
            validation succeeded and examine Issues to identify
            the individual structural problems.

            The supplied MolecularGraph, its Atoms collection,
            and its Bonds collection have not been modified.
            */
            return new ValidationResult(isValid, issues);
        }
    }
}