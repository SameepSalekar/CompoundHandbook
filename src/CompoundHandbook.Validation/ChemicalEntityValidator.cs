
/*
ChemicalEntityValidator provides the validation functionality required to examine
a ChemicalEntity before it is used by other components of the Compound Handbook.

A ChemicalEntity is an abstract base class that represents a chemical object
within the application's Domain layer. Different types of chemical entities,
such as Molecule, IonicSolid, Metal, and Polymer, inherit the common identifying
information defined by ChemicalEntity.

Every ChemicalEntity contains an Id, a DisplayName, and a collection of
ChemicalIdentifier objects called Identifiers.

The Id property stores the internal identifier used to distinguish the chemical
entity within the application. DisplayName stores the human-readable name that
can be presented to the user, while Identifiers contains additional identifying
information associated with the entity.

However, the existence of a ChemicalEntity object does not necessarily mean
that its identifying information is complete or valid.

For example, a ChemicalEntity may have an empty Id, a DisplayName containing
only whitespace, or an Identifiers collection containing an identifier whose
Value is missing.

These conditions can cause problems when other components attempt to identify,
resolve, classify, or process the chemical entity.

ChemicalEntityValidator is responsible for detecting these problems before
the ChemicalEntity is used for further processing.

The validator performs the following checks:
(i)   Whether the supplied ChemicalEntity object exists.
(ii)  Whether Id contains meaningful text.
(iii) Whether DisplayName contains meaningful text.
(iv)  Whether the Identifiers collection exists and contains at least one entry.
(v)   Whether every ChemicalIdentifier object exists.
(vi)  Whether every ChemicalIdentifier contains a meaningful Value.

Each problem discovered during validation is represented by a ValidationIssue.

A ValidationIssue contains information describing the problem, including its
ValidationCode, ValidationSeverity, Message, and Location.

ValidationCode.MissingRequiredValue identifies missing information required
for the basic identity of a ChemicalEntity.

These problems are assigned ValidationSeverity.Error because they prevent
the ChemicalEntity from satisfying the identification requirements of
the application.

The validator collects the discovered issues and returns a ValidationResult.
ValidationResult contains the overall IsValid state and the collection of issues.

ChemicalEntityValidator does not modify the ChemicalEntity being examined.

It also does not perform specialized chemical validation, such as examining
molecular connectivity, atomic valence, formal charge, or Lewis structures.

Those responsibilities belong to other validation components, including
IMolecularGraphValidator, IAtomChemistryValidator, IFormalChargeValidator,
and ILewisStructureValidator.

Keeping these responsibilities separate allows ChemicalEntityValidator to
focus on the common identifying information shared by chemical entities.
*/

/*
ChemicalEntityValidator is declared as a sealed class that implements
IChemicalEntityValidator.

The sealed keyword prevents another class from inheriting from this class.

IChemicalEntityValidator is an interface that defines the validation operation
without specifying how that operation must be implemented.

By implementing IChemicalEntityValidator, this class agrees to provide the
Validate(ChemicalEntity entity) method required by the interface.

The Validate method returns a ValidationResult object.

This implementation uses List<ValidationIssue> to collect the problems discovered
during validation. List<T> is a generic collection supplied by .NET that allows
multiple objects of the specified type to be stored together.

The Add(...) method inserts a new ValidationIssue into the collection whenever
a validation problem is discovered.

The method uses conditional statements to examine the properties of the supplied
ChemicalEntity and a foreach loop to inspect its ChemicalIdentifier objects.

Some validation conditions require an immediate return. For example, if the
ChemicalEntity object is null, its properties cannot be accessed safely.

Similarly, if Identifiers is null, the program cannot iterate through that
collection.

The implementation therefore returns an invalid ValidationResult after recording
these problems instead of attempting operations that could cause exceptions.

The string.IsNullOrWhiteSpace(...) method is used to determine whether an
identifier or display name contains meaningful text.

Finally, the implementation uses the LINQ Any(...) method to determine whether
the collected issues contain at least one ValidationSeverity.Error.

If an Error-level issue exists, IsValid is false. Otherwise, IsValid is true.

This separation allows the validation process to report several independent
problems without requiring the caller to inspect each property individually.
*/

using System.Collections.Generic;
using System.Linq;
using CompoundHandbook.Domain;

namespace CompoundHandbook.Validation
{
    /*
    ChemicalEntityValidator is the concrete implementation of
    IChemicalEntityValidator.

    It examines the common identifying information stored inside a
    ChemicalEntity and returns a ValidationResult describing any
    problems discovered.
    */
    public sealed class ChemicalEntityValidator : IChemicalEntityValidator
    {
        /*
        Validate examines the supplied ChemicalEntity and determines whether
        its required identifying information is valid.

        The entity parameter represents the ChemicalEntity object that needs
        to be examined.

        The method returns a ValidationResult containing the overall validation
        state and the collection of ValidationIssue objects.
        */
        public ValidationResult Validate(ChemicalEntity entity)
        {
            /*
            Create a List that will store every ValidationIssue discovered
            while examining the supplied ChemicalEntity.

            The collection is initially empty because no validation checks
            have been performed yet.
            */
            List<ValidationIssue> issues = new();

            /*
            Before accessing any properties, verify that the supplied
            ChemicalEntity object actually exists.

            The 'is null' expression checks whether entity refers to
            a null object rather than an existing ChemicalEntity instance.

            Without this check, accessing a property of a null entity
            would produce a NullReferenceException.
            */
            if (entity is null)
            {
                /*
                Create a ValidationIssue indicating that the required
                ChemicalEntity object was not supplied.

                MissingRequiredValue describes the problem and Error
                indicates that validation cannot succeed.

                The final argument identifies the location of the problem.
                */
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "A chemical entity is required.", "ChemicalEntity"));

                /*
                Since the ChemicalEntity object does not exist, no other
                properties can be examined.

                Return a ValidationResult with IsValid set to false and
                include the issue that was just recorded.
                */
                return new ValidationResult(false, issues);
            }

            /*
            Id stores the internal identifier associated with the
            ChemicalEntity.

            This identifier allows other components of the Compound Handbook
            to distinguish one chemical entity from another.

            string.IsNullOrWhiteSpace(...) returns true when the supplied
            string is null, empty, or contains only whitespace characters.

            Such a value does not provide a usable internal identifier
            for the chemical entity.
            */
            if (string.IsNullOrWhiteSpace(entity.Id))
            {
                // Record an Error because the chemical entity does not contain a usable internal identifier.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The chemical entity must contain an internal identifier.", "ChemicalEntity.Id"));
            }

            /*
            DisplayName stores the human-readable name associated with
            the ChemicalEntity.

            For example, a chemical entity may have a display name such
            as "Water", "Sodium Chloride", or "Carbon Dioxide".

            Other components may use DisplayName when presenting chemical
            information to the user.

            A null, empty, or whitespace-only DisplayName does not provide
            the meaningful display information required by the application.
            */
            if (string.IsNullOrWhiteSpace(entity.DisplayName))
            {
                // Record an Error because the chemical entity does not contain a usable display name.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The chemical entity must contain a display name.", "ChemicalEntity.DisplayName"));
            }

            /*
            Identifiers contains the collection of ChemicalIdentifier objects
            associated with the ChemicalEntity.

            A ChemicalIdentifier represents an identifying value together
            with the type of identifier being stored.

            Depending on its type, an identifier may represent a common name,
            systematic name, chemical formula, SMILES notation, InChI,
            InChIKey, or an external database identifier.

            Before inspecting the collection, verify that the collection
            reference itself is not null.
            */
            if (entity.Identifiers is null)
            {
                /*
                A missing Identifiers collection prevents the application
                from examining the chemical identifiers associated with
                the entity.

                Record the missing collection as a validation error.
                */
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The chemical entity must contain an identifier collection.", "ChemicalEntity.Identifiers"));

                /*
                Since Identifiers is null, attempting to access Count
                or iterate through the collection would be unsafe.

                Return the invalid ValidationResult while preserving
                any issues already discovered, including a missing
                Id or DisplayName.
                */
                return new ValidationResult(false, issues);
            }

            /*
            A collection can exist without containing any objects.

            The Count property returns the number of ChemicalIdentifier
            objects contained in Identifiers.

            Under the current validation rules, a ChemicalEntity must
            contain at least one ChemicalIdentifier.

            If Count is zero, the entity does not contain the additional
            identifying information required by this validator.
            */
            if (entity.Identifiers.Count == 0)
            {
                // Record an Error because the chemical entity contains no ChemicalIdentifier objects.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The chemical entity must contain at least one chemical identifier.", "ChemicalEntity.Identifiers"));
            }

            /*
            identifierIndex keeps track of the position of each
            ChemicalIdentifier inside the Identifiers collection.

            The index allows validation messages to identify the
            particular collection entry responsible for a problem.

            The first entry has index zero because C# collections
            generally use zero-based indexing.
            */
            int identifierIndex = 0;

            /*
            The foreach loop examines every ChemicalIdentifier stored
            in the ChemicalEntity.Identifiers collection.

            During each iteration, identifier refers to the current
            ChemicalIdentifier object being inspected.
            */
            foreach (ChemicalIdentifier identifier in entity.Identifiers)
            {
                /*
                Verify that the current ChemicalIdentifier reference
                is not null.

                Although the collection is intended to contain
                ChemicalIdentifier objects, an invalid collection
                may contain a null entry.

                Accessing properties of such an entry would produce
                a NullReferenceException.
                */
                if (identifier is null)
                {
                    /*
                    Record the position of the missing identifier.

                    String interpolation uses the $ prefix to insert
                    the value of identifierIndex into the issue location.
                    */
                    issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "A chemical-identifier entry is missing.", $"ChemicalEntity.Identifiers[{identifierIndex}]"));

                    /*
                    Increment the index before moving to the next entry.

                    The continue statement skips the remaining statements
                    inside the current foreach iteration because there
                    is no ChemicalIdentifier object to inspect.
                    */
                    identifierIndex++;
                    continue;
                }

                /*
                ChemicalIdentifier.Value stores the actual text associated
                with the identifier.

                For example, the value may contain a common chemical name,
                molecular formula, SMILES representation, or InChI string.

                The meaning of the value depends on the identifier's Type.

                Regardless of its type, an identifier whose Value is null,
                empty, or contains only whitespace cannot provide usable
                identifying information.

                string.IsNullOrWhiteSpace(...) detects these conditions.
                */
                if (string.IsNullOrWhiteSpace(identifier.Value))
                {
                    // Record an Error because the ChemicalIdentifier does not contain a meaningful Value.
                    issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "A chemical identifier must contain a value.", $"ChemicalEntity.Identifiers[{identifierIndex}].Value"));
                }

                // Increment the index before examining the next ChemicalIdentifier.
                identifierIndex++;
            }

            /*
            After examining the ChemicalEntity, determine whether any
            Error-level ValidationIssue was discovered.

            LINQ provides the Any(...) extension method, which returns
            true when at least one item satisfies the supplied condition.

            The lambda expression examines the Severity property of
            each ValidationIssue.

            The == operator compares the issue's Severity with
            ValidationSeverity.Error.

            The ! operator reverses the Boolean result returned by Any(...).

            Therefore, isValid becomes true only when the issues collection
            does not contain any Error-level ValidationIssue.
            */
            bool isValid = !issues.Any(issue => issue.Severity == ValidationSeverity.Error);

            /*
            Create the final ValidationResult using the computed isValid
            value and the complete collection of discovered issues.

            This allows the caller to determine whether validation succeeded
            and inspect the individual problems when validation fails.

            The supplied ChemicalEntity has not been modified.
            */
            return new ValidationResult(isValid, issues);
        }
    }
}