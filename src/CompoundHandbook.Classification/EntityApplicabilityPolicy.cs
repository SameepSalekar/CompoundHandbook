
/*
EntityApplicabilityPolicy provides the functionality required to determine
which chemical operations can meaningfully be performed on a ChemicalEntity
within the Compound Handbook.

Chemical classification and operation applicability are two separate
responsibilities within the application.

Chemical classification determines which categories describe a chemical
entity.

For example, a classification rule may determine that a molecule belongs
to ChemicalCategory.Organic or ChemicalCategory.Inorganic.

Operation applicability determines which features of the Compound Handbook
can be used with that entity.

For example, a molecular entity may support Lewis-structure generation,
condensed-structure generation, or skeletal-structure generation.

These decisions are related but are not identical.

A chemical category describes a characteristic of the entity.

A ChemicalOperation represents an operation that the application
can perform using the information associated with that entity.

Within the Compound Handbook architecture, ChemicalEntityClassifier
coordinates the classification process.

It receives classification contributions from components implementing
IChemicalClassificationRule.

OrganicClassificationRule contributes ChemicalCategory.Organic
when its organic-classification conditions are satisfied.

InorganicClassificationRule contributes ChemicalCategory.Inorganic
when its inorganic-classification conditions are satisfied.

Neither classification rule determines which structure-generation
operations should be available.

That responsibility belongs to IEntityApplicabilityPolicy.

EntityApplicabilityPolicy provides the concrete implementation
of this operation-applicability contract.

It examines both the ChemicalEntity and the ChemicalCategory
values already determined for that entity.

This is necessary because operation applicability may depend
on the entity's structural type and its chemical classification.

The current Compound Handbook structure-generation subsystem
supports three relevant ChemicalOperation values.

GenerateLewisStructure represents the operation used to generate
a Lewis-structure representation.

GenerateCondensedStructure represents the operation used to generate
a condensed textual representation of molecular connectivity.

GenerateSkeletalStructure represents the operation used to generate
a graphical skeletal representation of molecular connectivity.

These operations require molecular structural information.

The current Domain model provides that information through Molecule.

A Molecule exposes its molecular connectivity through MolecularGraph.

MolecularGraph contains the atoms and bonds needed by the current
structure-generation implementations.

Therefore, Molecule is the primary ChemicalEntity type supported
by the current applicability policy.

Every Molecule is assigned GenerateLewisStructure.

Every Molecule is also assigned GenerateCondensedStructure.

These assignments are based on the availability of molecular
connectivity within the Molecule domain model.

Skeletal-structure generation is handled more selectively.

Skeletal representations are particularly useful for organic
molecular structures.

Therefore, the current policy enables GenerateSkeletalStructure
only when the supplied entity is a Molecule and its category
collection contains ChemicalCategory.Organic.

This means that a Molecule classified as Organic receives
three structure-generation operations.

A Molecule without the Organic category receives only
GenerateLewisStructure and GenerateCondensedStructure.

The policy does not independently determine whether the
Molecule is organic.

That classification decision has already been performed
by the classification subsystem.

EntityApplicabilityPolicy uses the supplied category collection
rather than repeating the organic-classification algorithm.

This avoids duplicating chemical classification logic
inside the operation-applicability component.

The current policy does not automatically assign molecular
structure-generation operations to IonicSolid entities.

Ionic solids represent extended ionic arrangements rather
than ordinary discrete molecular structures.

The current molecular structure generators are not intended
to describe complete ionic crystal structures.

Similarly, NetworkCovalentSolid entities do not automatically
receive the current molecular structure-generation operations.

Network-covalent solids represent extended covalent networks
that require structural representations different from
those used for ordinary discrete molecules.

Metal entities also receive no operations under
the current applicability policy.

A bulk metallic substance is not represented as
an ordinary discrete molecule.

Polymer entities are likewise not assigned molecular
structure-generation operations automatically.

The current Polymer domain model does not provide enough
polymer-specific structural information for this policy
to safely enable the existing molecular generators.

Returning no operations does not mean that these entities
can never be supported by the Compound Handbook.

It means only that the current ChemicalOperation set
does not define a suitable supported operation for them.

Future versions may introduce specialized operations
for crystal structures, lattice representations,
polymer repeat-unit diagrams, or other chemical
structure representations.

Those capabilities should be introduced deliberately
rather than assigning existing molecular operations
to incompatible entity types.

EntityApplicabilityPolicy performs the following operations:
(i)   Verify that a ChemicalEntity object was supplied.
(ii)  Verify that a ChemicalCategory collection was supplied.
(iii) Create an initially empty collection of ChemicalOperation values.
(iv)  Determine whether the ChemicalEntity is a Molecule.
(v)   Add Lewis-structure generation for a Molecule.
(vi)  Add condensed-structure generation for a Molecule.
(vii) Check whether the Molecule has the Organic category.
(viii) Add skeletal-structure generation when Organic is present.
(ix)  Return the completed collection of applicable operations.

The policy does not modify the supplied ChemicalEntity.

It also does not modify the supplied ChemicalCategory collection.

Its responsibility is to examine the available entity and
classification information and return the operations supported
by the current Compound Handbook architecture.
*/

/*
EntityApplicabilityPolicy is declared as a sealed class that implements
IEntityApplicabilityPolicy.

The sealed keyword prevents another class from inheriting from this class.

IEntityApplicabilityPolicy is an interface that defines the operation
required to determine which ChemicalOperation values are applicable
to a ChemicalEntity.

By implementing IEntityApplicabilityPolicy, this class agrees
to provide the GetApplicableOperations method required
by the interface.

The method receives two parameters.

The entity parameter contains the ChemicalEntity being evaluated.

The categories parameter contains the ChemicalCategory values
already determined for that entity.

The method returns IReadOnlyCollection<ChemicalOperation>.

IReadOnlyCollection<T> is an interface that exposes collection
information and enumeration without providing methods
for adding or removing elements through that interface.

This allows the calling component to examine the applicable
operations without receiving a mutable List<T> interface.

Internally, the implementation uses List<ChemicalOperation>.

List<T> is a generic collection that supports dynamically
adding elements as the applicability conditions are evaluated.

The list begins empty.

ChemicalOperation values are added only when the supplied
entity satisfies the corresponding applicability conditions.

The implementation uses ArgumentNullException.ThrowIfNull(...)
to verify that both required parameters are present.

ArgumentNullException is an exception used when a method
receives a null argument that is not permitted.

The implementation uses C# pattern matching to determine
whether the supplied ChemicalEntity is a Molecule.

The expression 'entity is Molecule' returns true
when the entity is an instance of Molecule.

When this condition is satisfied, the policy adds
GenerateLewisStructure and GenerateCondensedStructure.

The implementation then examines the category collection
using the Contains(...) extension method.

Contains(...) determines whether a collection includes
a specified value.

In this implementation, it checks whether categories
contains ChemicalCategory.Organic.

The extension method is provided through System.Linq.

If the Organic category is present, the policy also
adds GenerateSkeletalStructure.

The policy uses the Add(...) method to append operations
to the working List<ChemicalOperation>.

The order in which the operations are added is preserved
in the resulting array.

For an Organic Molecule, the resulting order is
GenerateLewisStructure, GenerateCondensedStructure,
and GenerateSkeletalStructure.

For another Molecule, the resulting order contains
GenerateLewisStructure followed by GenerateCondensedStructure.

For entity types that do not satisfy the Molecule condition,
the list remains empty.

Finally, ToArray() creates an array containing
the applicable operations.

Arrays implement IReadOnlyCollection<T>, so the returned
array satisfies the interface contract.

Creating the array also prevents the caller from receiving
the method's internal mutable List<ChemicalOperation> instance.

However, an array is still mutable when accessed through
an array reference or another mutable interface.

Therefore, IReadOnlyCollection<T> provides a read-only
interface contract rather than guaranteeing deep immutability.

The class does not perform chemical classification,
molecular validation, or structure generation itself.

Those responsibilities remain assigned to other components
within the Compound Handbook architecture.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using CompoundHandbook.Domain;

namespace CompoundHandbook.Classification
{
    /*
    EntityApplicabilityPolicy is the concrete implementation
    of IEntityApplicabilityPolicy.

    It determines which ChemicalOperation values are supported
    for a ChemicalEntity using its domain type and the
    ChemicalCategory values already assigned to it.

    The policy currently focuses on molecular
    structure-generation operations.
    */
    public sealed class EntityApplicabilityPolicy : IEntityApplicabilityPolicy
    {
        /*
        GetApplicableOperations determines which chemical operations
        are applicable to the supplied ChemicalEntity.

        The entity parameter represents the chemical entity
        whose supported operations should be determined.

        The categories parameter contains the chemical
        classifications already identified for that entity.

        The method uses both parameters to evaluate
        the current operation-applicability policy.

        It returns an IReadOnlyCollection<ChemicalOperation>
        containing the operations supported for the entity.

        When no operation is applicable, the returned
        collection is empty.

        The method does not modify either input parameter.
        */
        public IReadOnlyCollection<ChemicalOperation> GetApplicableOperations(ChemicalEntity entity, IReadOnlyCollection<ChemicalCategory> categories)
        {
            /*
            Verify that a ChemicalEntity object was supplied.

            ArgumentNullException.ThrowIfNull(...) examines
            the supplied reference and throws an
            ArgumentNullException when entity is null.

            The policy requires a ChemicalEntity because
            operation applicability depends partly
            on the entity's domain type.

            Without this object, the policy cannot
            determine whether the entity is a Molecule
            or another supported ChemicalEntity type.

            Rejecting a null argument immediately prevents
            subsequent operations from accessing a null reference.
            */
            ArgumentNullException.ThrowIfNull(entity);

            /*
            Verify that a ChemicalCategory collection was supplied.

            The categories parameter contains the classifications
            already determined for the ChemicalEntity.

            These categories are required because certain
            operations depend on chemical classification.

            For example, GenerateSkeletalStructure is enabled
            only when the entity is a Molecule and the
            category collection contains Organic.

            A null category collection would prevent
            the policy from evaluating that condition.

            ThrowIfNull(...) rejects the missing collection
            before applicability evaluation begins.

            An empty collection is permitted because
            the policy can still evaluate the entity type.
            */
            ArgumentNullException.ThrowIfNull(categories);

            /*
            Create the working collection used to accumulate
            applicable ChemicalOperation values.

            List<ChemicalOperation> is a generic collection
            that stores ChemicalOperation enumeration values.

            The new() expression uses target-typed object
            creation.

            Because the variable type is already declared
            as List<ChemicalOperation>, the compiler can
            determine which type should be instantiated.

            The collection begins empty.

            Operations are added only when the policy
            establishes that they are appropriate
            for the supplied ChemicalEntity.

            The collection is local to this method,
            so it is not shared between policy evaluations.
            */
            List<ChemicalOperation> applicableOperations = new();

            /*
            Determine whether the supplied ChemicalEntity
            is an instance of Molecule.

            The expression 'entity is Molecule' uses
            C# type pattern matching.

            It evaluates to true when the supplied
            entity is compatible with the Molecule type.

            Molecule is the primary entity type supported
            by the current structure-generation operations.

            A Molecule exposes molecular connectivity
            through its MolecularGraph.

            That graph provides the information required
            by the current Lewis, condensed, and skeletal
            structure-generation components.

            If the condition is false, this block is skipped
            and no operations are added by the current policy.
            */
            if (entity is Molecule)
            {
                /*
                Add GenerateLewisStructure to the collection
                of applicable operations.

                ChemicalOperation.GenerateLewisStructure
                identifies the operation used to generate
                a Lewis-structure representation.

                The current Lewis-structure generator
                receives a MolecularGraph and produces
                a LewisStructureModel.

                Under the current applicability policy,
                every Molecule supports this operation.

                List.Add(...) appends the enumeration value
                to the end of applicableOperations.

                This becomes the first operation
                in the resulting collection.
                */
                applicableOperations.Add(ChemicalOperation.GenerateLewisStructure);

                /*
                Add GenerateCondensedStructure to the collection
                of applicable operations.

                ChemicalOperation.GenerateCondensedStructure
                identifies the operation used to generate
                a condensed textual structural representation.

                The current condensed-structure generator
                receives a MolecularGraph and produces
                a TextStructureRepresentation.

                Under the current applicability policy,
                every Molecule supports this operation.

                List.Add(...) appends the enumeration value
                after GenerateLewisStructure.

                The resulting collection therefore preserves
                the operation order established by this method.
                */
                applicableOperations.Add(ChemicalOperation.GenerateCondensedStructure);

                /*
                Determine whether the supplied category collection
                contains ChemicalCategory.Organic.

                The Contains(...) extension method examines
                the categories collection and determines
                whether the specified value is present.

                ChemicalCategory.Organic identifies
                the Organic chemical category.

                Contains(...) returns true when Organic
                exists anywhere in the collection.

                Otherwise, it returns false.

                The resulting Boolean value is stored
                in the local variable named isOrganic.

                This check uses the classification results
                already supplied to the policy.

                It does not independently examine the
                MolecularGraph for carbon or attempt
                to repeat organic-classification logic.
                */
                bool isOrganic = categories.Contains(ChemicalCategory.Organic);

                /*
                Determine whether skeletal-structure generation
                should be enabled for the Molecule.

                Skeletal representations are particularly useful
                for organic molecular structures.

                Under the current Compound Handbook policy,
                GenerateSkeletalStructure requires two conditions.

                The entity must be a Molecule.

                The category collection must contain
                ChemicalCategory.Organic.

                The first condition is already satisfied
                because execution is inside the Molecule block.

                The isOrganic variable represents
                the second condition.

                If isOrganic is true, the skeletal
                generation operation is added.

                If isOrganic is false, the operation
                is not added.
                */
                if (isOrganic)
                {
                    /*
                    Add GenerateSkeletalStructure to the collection
                    of applicable ChemicalOperation values.

                    ChemicalOperation.GenerateSkeletalStructure
                    identifies the operation used to generate
                    a graphical skeletal representation.

                    The current skeletal-structure generator
                    coordinates molecular layout generation
                    and SVG rendering.

                    Under this policy, the operation is enabled
                    only for Molecule entities classified as Organic.

                    List.Add(...) appends the operation after
                    GenerateLewisStructure and
                    GenerateCondensedStructure.

                    An Organic Molecule therefore receives
                    all three current structure-generation
                    operations in that order.
                    */
                    applicableOperations.Add(ChemicalOperation.GenerateSkeletalStructure);
                }
            }

            /*
            The current policy does not automatically assign
            molecular structure-generation operations to
            IonicSolid, NetworkCovalentSolid, Metal, or Polymer.

            This is intentional.

            IonicSolid represents an ionic solid rather than
            an ordinary discrete molecular structure.

            NetworkCovalentSolid represents an extended
            covalent network.

            Metal represents a metallic chemical entity
            that is not modeled as an ordinary molecule.

            Polymer may require repeat-unit information
            and specialized structural representation rules
            that the current policy does not define.

            The existing structure-generation operations
            are centered on MolecularGraph-based
            molecular representations.

            Assigning those operations to incompatible
            entity types would imply functionality
            that the current architecture does not provide.

            Because these entity types do not satisfy
            the Molecule condition, applicableOperations
            remains empty for them.

            Future versions may introduce operations
            for crystal structures, lattice diagrams,
            polymer repeat units, or other specialized
            chemical representations.

            Their applicability conditions can then
            be added deliberately to this policy.
            */

            /*
            Convert the working List<ChemicalOperation>
            into an array.

            ToArray() creates a new array containing
            the elements currently stored in the list.

            The resulting array preserves the order
            in which operations were added.

            Arrays implement IReadOnlyCollection<T>,
            so the returned array satisfies the
            IEntityApplicabilityPolicy interface contract.

            The caller receives the completed collection
            without receiving the internal mutable List
            used during applicability evaluation.

            If no operations were added, ToArray()
            returns an empty array.

            This completes the applicability evaluation.
            */
            return applicableOperations.ToArray();
        }
    }
}