
/*
ValidationDecisionPolicy provides the functionality required to determine whether
a chemical operation should continue or stop after validation has been performed.

The Compound Handbook uses validation components to examine chemical objects
before those objects are processed by other parts of the application.

A validation component produces a ValidationResult containing information about
the problems discovered while examining the supplied chemical information.

For example, validation may discover missing required values, invalid element
counts, duplicate atom identifiers, unknown bond endpoints, self-bonds, duplicate
bonds, invalid bond orders, disconnected molecular graphs, or unsupported
chemical cases.

However, discovering validation problems and deciding how the application should
respond to those problems are two separate responsibilities.

A validator determines which validation problems exist.

ValidationDecisionPolicy interprets those problems and determines whether the
requested chemical operation is permitted to continue.

This distinction is important because not every validation issue necessarily
requires the application to stop processing.

For example, a warning may indicate a potential concern without making the
requested operation impossible.

Similarly, an unsupported chemical case does not necessarily mean that the
chemical information is intrinsically invalid. It may instead mean that the
current implementation does not support the requested chemical operation.

ValidationDecisionPolicy is responsible for distinguishing these situations
and producing an appropriate ValidationDecision.

The policy supports four possible decision kinds:
(i)   Continue indicates that validation discovered no condition requiring the requested operation to stop.
(ii)  ContinueWithWarnings indicates that warning-level issues were discovered, but no condition requiring the operation to stop was found.
(iii) StopInvalid indicates that validation discovered an invalid condition that prevents further processing.
(iv)  StopUnsupported indicates that the current implementation does not support the chemical case represented by the validation result.

The decision process first checks whether the validation result contains an
UnsupportedChemicalCase issue.

If such an issue exists, the policy returns StopUnsupported.

Otherwise, the policy checks whether any Error-level validation issues exist.

If an Error-level issue exists, the policy returns StopInvalid.

The policy also checks the overall IsValid property of ValidationResult.
If IsValid is false, processing stops even when the Issues collection does
not contain an Error-level issue.

If no stopping condition exists, the policy examines whether any Warning-level
issues were discovered.

When warnings exist, the policy returns ContinueWithWarnings.

If no unsupported case, error, invalid result, or warning exists, the policy
returns Continue.

The policy also collects the human-readable messages associated with the
validation issues so that the caller can understand the reasons behind
the resulting decision.

ValidationDecisionPolicy does not modify the supplied ValidationResult or
any of its ValidationIssue objects.

Its responsibility is to interpret the validation outcome and return a
ValidationDecision describing how the application should proceed.
*/

/*
ValidationDecisionPolicy is declared as a sealed class that implements
IValidationDecisionPolicy.

The sealed keyword prevents another class from inheriting from this class.

IValidationDecisionPolicy is an interface that defines the operation used
to interpret validation results without specifying its implementation.

By implementing IValidationDecisionPolicy, this class agrees to provide
the Decide(ValidationResult result, ChemicalOperation operation) method.

The Decide method receives a ValidationResult and a ChemicalOperation.

ValidationResult contains the overall validation state and the individual
ValidationIssue objects discovered during validation.

ChemicalOperation identifies the chemical operation for which the validation
result is being interpreted.

The existing validation model does not yet define different decision rules
for individual ChemicalOperation values.

Therefore, this implementation accepts the operation parameter as required
by the interface but applies the same decision rules to every operation.

The method returns a ValidationDecision containing a ValidationDecisionKind
and a collection of human-readable messages.

This implementation uses List<string> to store the messages extracted
from the validation issues.

List<T> is a generic collection supplied by .NET. In this implementation,
the generic type argument string indicates that the collection stores text.

The implementation also uses several Language Integrated Query methods,
commonly referred to as LINQ.

Select(...) transforms each ValidationIssue into its Message string.

ToList() creates a List<string> containing the resulting messages.

Any(...) determines whether at least one ValidationIssue satisfies
a particular condition.

Lambda expressions are used to describe the conditions examined by Any(...)
and the transformation performed by Select(...).

Conditional statements determine which ValidationDecisionKind should be
returned based on the validation issues and overall validation state.

The order of these conditions is important.

UnsupportedChemicalCase is examined before general Error-level issues so
that unsupported chemical cases are distinguished from invalid input.

Error-level issues are examined before warnings because errors prevent
normal processing from continuing.

Finally, the policy checks warnings before returning Continue.

This implementation does not modify the validation information it receives.
It only interprets that information and constructs a ValidationDecision.
*/

using System.Collections.Generic;
using System.Linq;
using CompoundHandbook.Classification;

namespace CompoundHandbook.Validation
{
    /*
    ValidationDecisionPolicy is the concrete implementation of
    IValidationDecisionPolicy.

    It interprets a ValidationResult and determines whether the requested
    chemical operation should continue, continue with warnings, or stop.
    */
    public sealed class ValidationDecisionPolicy : IValidationDecisionPolicy
    {
        /*
        Decide examines the supplied ValidationResult and determines
        which ValidationDecisionKind should be returned.

        The result parameter contains the outcome of the validation
        process, including the overall validity state and any issues.

        The operation parameter identifies the chemical operation for
        which the validation result is being interpreted.

        The method returns a ValidationDecision containing the decision
        kind and the messages associated with the validation result.
        */
        public ValidationDecision Decide(ValidationResult result, ChemicalOperation operation)
        {
            /*
            Before examining the validation issues, verify that a
            ValidationResult object was actually supplied.

            The 'is null' expression determines whether result refers
            to a null object rather than an existing ValidationResult.

            Without a ValidationResult, the policy cannot determine
            whether the supplied chemical information passed validation.

            Processing must not continue when the required validation
            outcome is unavailable.
            */
            if (result is null)
            {
                /*
                Create a List<string> containing a message explaining
                why the validation decision cannot proceed normally.

                The collection initializer inserts the message into
                the List when the object is created.

                This message is necessary because there is no
                ValidationResult from which messages can be extracted.
                */
                List<string> missingResultMessages = new()
                {
                    "A validation result is required before a validation decision can be made."
                };

                /*
                Return StopInvalid because the required validation
                result was not supplied.

                This represents an invalid processing state rather
                than an unsupported chemical case.

                The returned ValidationDecision includes the message
                explaining why processing must stop.
                */
                return new ValidationDecision(ValidationDecisionKind.StopInvalid, missingResultMessages);
            }

            /*
            ValidationResult.Issues contains the ValidationIssue objects
            produced during the validation process.

            Each ValidationIssue contains a Message property describing
            the corresponding validation problem.

            The Select(...) method transforms every ValidationIssue
            into its Message string.

            The lambda expression 'issue => issue.Message' specifies
            which property should be extracted from each issue.

            ToList() creates a concrete List<string> containing
            the resulting messages.

            These messages are preserved in the ValidationDecision
            so that the caller can understand the validation outcome.
            */
            List<string> messages = result.Issues.Select(issue => issue.Message).ToList();

            /*
            Determine whether the validation result contains an
            UnsupportedChemicalCase issue.

            ValidationCode.UnsupportedChemicalCase indicates that
            the current application does not support a particular
            chemical case.

            An unsupported chemical case is different from an
            intrinsically invalid chemical object.

            For example, the chemical information may be meaningful,
            but the Compound Handbook may not yet implement the
            functionality required to process it.

            LINQ's Any(...) method returns true when at least one
            ValidationIssue satisfies the supplied condition.

            The lambda expression compares each issue's Code with
            ValidationCode.UnsupportedChemicalCase.
            */
            bool containsUnsupportedChemicalCase = result.Issues.Any(issue => issue.Code == ValidationCode.UnsupportedChemicalCase);

            /*
            If an UnsupportedChemicalCase issue exists, the policy
            returns StopUnsupported.

            This check occurs before general Error-level validation
            because the policy gives unsupported cases precedence.

            Even when other issues are present, the decision retains
            the distinction between unsupported functionality and
            invalid chemical information.

            The messages collection preserves the explanations
            associated with the discovered validation issues.
            */
            if (containsUnsupportedChemicalCase)
            {
                return new ValidationDecision(ValidationDecisionKind.StopUnsupported, messages);
            }

            /*
            Determine whether any Error-level ValidationIssue exists.

            ValidationSeverity.Error identifies a condition that
            prevents the requested chemical operation from continuing
            under the current validation rules.

            LINQ's Any(...) method examines the collection and returns
            true when at least one issue has Error severity.

            The == operator compares the Severity property with
            ValidationSeverity.Error.
            */
            bool containsErrors = result.Issues.Any(issue => issue.Severity == ValidationSeverity.Error);

            /*
            If an Error-level issue exists, the chemical information
            does not satisfy the requirements for continued processing.

            Return StopInvalid to prevent the requested operation
            from continuing with invalid input.

            The returned messages explain the problems discovered
            during validation.
            */
            if (containsErrors)
            {
                return new ValidationDecision(ValidationDecisionKind.StopInvalid, messages);
            }

            /*
            ValidationResult also contains an IsValid property that
            represents the overall outcome of the validation process.

            Normally, IsValid should be false when an Error-level
            ValidationIssue exists and true when no such issue exists.

            However, a ValidationResult could report IsValid as false
            without containing an Error-level issue.

            The policy must not assume that processing is permitted
            simply because no Error-level issue was found.

            The ! operator reverses the Boolean value of IsValid.

            Therefore, !result.IsValid is true when the overall
            validation result explicitly indicates failure.
            */
            if (!result.IsValid)
            {
                /*
                Return StopInvalid because the validation result
                explicitly indicates that validation failed.

                This prevents an inconsistent ValidationResult from
                being interpreted as permission to continue.
                */
                return new ValidationDecision(ValidationDecisionKind.StopInvalid, messages);
            }

            /*
            At this point, the validation result contains no
            UnsupportedChemicalCase issue and no Error-level issue.

            The overall IsValid property also indicates that
            validation succeeded.

            The next step is to determine whether any Warning-level
            ValidationIssue was discovered.

            ValidationSeverity.Warning represents a condition that
            should be communicated to the caller but does not
            automatically prevent processing.

            LINQ's Any(...) method returns true when at least one
            issue has Warning severity.
            */
            bool containsWarnings = result.Issues.Any(issue => issue.Severity == ValidationSeverity.Warning);

            /*
            If Warning-level issues exist, return
            ContinueWithWarnings.

            This decision indicates that the requested operation
            may proceed, but the caller should be informed about
            the concerns discovered during validation.

            The messages collection contains the explanations
            associated with those issues.
            */
            if (containsWarnings)
            {
                return new ValidationDecision(ValidationDecisionKind.ContinueWithWarnings, messages);
            }

            /*
            If execution reaches this point, the validation result
            contains no condition requiring processing to stop.

            No UnsupportedChemicalCase issue exists, no Error-level
            issue exists, IsValid is true, and no Warning-level
            issue was discovered.

            The requested chemical operation can therefore
            continue normally.

            Any informational messages already present in the
            validation result remain available in messages.

            Return Continue together with the collected messages.
            */
            return new ValidationDecision(ValidationDecisionKind.Continue, messages);
        }
    }
}