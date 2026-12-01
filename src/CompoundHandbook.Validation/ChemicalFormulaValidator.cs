
/*
ChemicalFormulaValidator provides the validation functionality required to examine
a ChemicalFormula before it is used by other components of the Compound Handbook.

A ChemicalFormula stores information about the elemental composition of a chemical
substance. This information includes the original formula text, the kind of formula,
and the collection of elements together with their corresponding quantities.

However, the existence of a ChemicalFormula object does not necessarily mean that
the information stored inside it is valid.

For example, a ChemicalFormula may have an empty OriginalText property, an empty
ElementCounts collection, or an ElementCount whose Count is zero or negative.

These conditions can cause problems when other components attempt to calculate
molar mass, determine percent composition, or perform chemical analysis.

ChemicalFormulaValidator is responsible for detecting these structural problems
before the ChemicalFormula is used for further processing.

The validator performs the following checks:
(i)   Whether the supplied ChemicalFormula object exists.
(ii)  Whether OriginalText contains meaningful text.
(iii) Whether the ElementCounts collection exists and contains at least one entry.
(iv)  Whether every ElementCount references an Element.
(v)   Whether every ElementCount contains a positive Count.

Each problem discovered during validation is represented by a ValidationIssue.

A ValidationIssue contains information describing the problem, including its
ValidationCode, ValidationSeverity, Message, and Location.

ValidationCode.MissingRequiredValue identifies missing information, while
ValidationCode.InvalidElementCount identifies an invalid elemental quantity.

These problems are assigned ValidationSeverity.Error because they prevent the
ChemicalFormula from satisfying the structural requirements of the application.

The validator collects the discovered issues and returns a ValidationResult.
ValidationResult contains the overall IsValid state and the collection of issues.

ChemicalFormulaValidator does not modify the ChemicalFormula being examined.
It also does not determine whether the formula represents a chemically realizable
substance. Its responsibility is limited to checking the structural information
required by the existing Compound Handbook validation contract.
*/

/*
ChemicalFormulaValidator is declared as a sealed class that implements
IChemicalFormulaValidator.

The sealed keyword prevents another class from inheriting from this class.

IChemicalFormulaValidator is an interface that defines the validation operation
without specifying how that operation must be implemented.

By implementing IChemicalFormulaValidator, this class agrees to provide the
Validate(ChemicalFormula formula) method required by the interface.

The Validate method returns a ValidationResult object.

This implementation uses List<ValidationIssue> to collect the problems discovered
during validation. List<T> is a generic collection supplied by .NET that allows
multiple objects of the specified type to be stored together.

The Add(...) method inserts a new ValidationIssue into the collection whenever
a validation problem is discovered.

The method uses conditional statements to examine the properties of the supplied
ChemicalFormula and a foreach loop to inspect its ElementCount objects.

Some validation conditions require an immediate return. For example, if the
ChemicalFormula object is null, its properties cannot be accessed safely.

Similarly, if ElementCounts is null, the program cannot iterate through that
collection.

The implementation therefore returns an invalid ValidationResult after recording
these problems instead of attempting operations that could cause exceptions.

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
    ChemicalFormulaValidator is the concrete implementation of
    IChemicalFormulaValidator.

    It examines the structural information stored inside a ChemicalFormula
    and returns a ValidationResult describing any problems discovered.
    */
    public sealed class ChemicalFormulaValidator : IChemicalFormulaValidator
    {
        /*
        Validate examines the supplied ChemicalFormula and determines whether
        its required structural information is valid.

        The formula parameter represents the ChemicalFormula object that needs
        to be examined.

        The method returns a ValidationResult containing the overall validation
        state and the collection of ValidationIssue objects.
        */
        public ValidationResult Validate(ChemicalFormula formula)
        {
            /*
            Create a List that will store every ValidationIssue discovered
            while examining the supplied ChemicalFormula.

            The collection is initially empty because no validation checks
            have been performed yet.
            */
            List<ValidationIssue> issues = new();

            /*
            Before accessing any properties, verify that the supplied
            ChemicalFormula object actually exists.

            The 'is null' expression checks whether formula refers to
            a null object rather than an existing ChemicalFormula instance.

            Without this check, accessing a property of a null formula
            would produce a NullReferenceException.
            */
            if (formula is null)
            {
                /*
                Create a ValidationIssue indicating that the required
                ChemicalFormula object was not supplied.

                MissingRequiredValue describes the problem and Error
                indicates that validation cannot succeed.

                The final argument identifies the location of the problem.
                */
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "A chemical formula is required.", "ChemicalFormula"));

                /*
                Since the ChemicalFormula object does not exist, no other
                properties can be examined.

                Return a ValidationResult with IsValid set to false and
                include the issue that was just recorded.
                */
                return new ValidationResult(false, issues);
            }

            /*
            OriginalText stores the textual representation of the formula.

            For example, a chemical formula may contain text such as
            "H2O", "CO2", or "NaCl".

            string.IsNullOrWhiteSpace(...) returns true when the supplied
            string is null, empty, or contains only whitespace characters.

            Such a value does not provide the original formula text
            required by the current validation rules.
            */
            if (string.IsNullOrWhiteSpace(formula.OriginalText))
            {
                // Record an Error because the original chemical formula text is missing.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The chemical formula must contain original formula text.", "ChemicalFormula.OriginalText"));
            }

            /*
            ElementCounts contains the elemental composition represented
            by the ChemicalFormula.

            Each ElementCount associates an Element with the number of
            times that element occurs in the formula.

            Before inspecting the collection, verify that the collection
            reference itself is not null.
            */
            if (formula.ElementCounts is null)
            {
                /*
                A missing ElementCounts collection prevents the application
                from determining the elemental composition of the formula.
                */
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The chemical formula must contain an element-count collection.", "ChemicalFormula.ElementCounts"));

                /*
                Since ElementCounts is null, attempting to access Count
                or iterate through the collection would be unsafe.

                Return the invalid ValidationResult while preserving
                any issues already discovered, including a missing
                OriginalText value.
                */
                return new ValidationResult(false, issues);
            }

            /*
            A collection can exist without containing any objects.

            The Count property returns the number of entries contained
            in ElementCounts.

            If Count is zero, the ChemicalFormula does not contain any
            elemental quantities and therefore fails structural validation.
            */
            if (formula.ElementCounts.Count == 0)
            {
                // Record an Error because the formula contains no elemental composition.
                issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "The chemical formula must contain at least one element count.", "ChemicalFormula.ElementCounts"));
            }

            /*
            elementCountIndex keeps track of the position of each ElementCount
            inside the ElementCounts collection.

            The index allows validation messages to identify the particular
            collection entry responsible for a problem.

            The first entry has index zero because C# collections generally
            use zero-based indexing.
            */
            int elementCountIndex = 0;

            /*
            The foreach loop examines every ElementCount stored in the
            ChemicalFormula.ElementCounts collection.

            During each iteration, elementCount refers to the current
            ElementCount object being inspected.
            */
            foreach (ElementCount elementCount in formula.ElementCounts)
            {
                /*
                Verify that the current ElementCount reference is not null.

                Although the collection is intended to contain ElementCount
                objects, an invalid collection may contain a null entry.

                Accessing properties of such an entry would produce
                a NullReferenceException.
                */
                if (elementCount is null)
                {
                    /*
                    Record the position of the missing entry.

                    String interpolation uses the $ prefix to insert
                    the value of elementCountIndex into the message location.
                    */
                    issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "An element-count entry is missing.", $"ChemicalFormula.ElementCounts[{elementCountIndex}]"));

                    /*
                    Increment the index before moving to the next entry.

                    The continue statement skips the remaining statements
                    inside the current foreach iteration.
                    */
                    elementCountIndex++;
                    continue;
                }

                /*
                Every ElementCount must reference the Element whose quantity
                is being represented.

                For example, the elemental composition of water includes
                hydrogen and oxygen, each associated with its own count.

                If Element is null, the quantity cannot be associated
                with a particular chemical element.
                */
                if (elementCount.Element is null)
                {
                    // Record an Error because the ElementCount has no associated Element.
                    issues.Add(new ValidationIssue(ValidationCode.MissingRequiredValue, ValidationSeverity.Error, "An element count must reference an element.", $"ChemicalFormula.ElementCounts[{elementCountIndex}].Element"));
                }

                /*
                ElementCount.Count represents the quantity of the associated
                element inside the chemical formula.

                For example, H2O contains two hydrogen atoms and one oxygen
                atom, so their respective element counts are 2 and 1.

                A count of zero or a negative number cannot represent a
                meaningful elemental quantity in this formula model.

                The <= operator returns true when Count is less than
                or equal to zero.
                */
                if (elementCount.Count <= 0)
                {
                    // Record an InvalidElementCount Error for a nonpositive elemental quantity.
                    issues.Add(new ValidationIssue(ValidationCode.InvalidElementCount, ValidationSeverity.Error, "An element count must be greater than zero.", $"ChemicalFormula.ElementCounts[{elementCountIndex}].Count"));
                }

                // Increment the index before examining the next ElementCount.
                elementCountIndex++;
            }

            /*
            After examining the ChemicalFormula, determine whether any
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

            The supplied ChemicalFormula has not been modified.
            */
            return new ValidationResult(isValid, issues);
        }
    }
}
