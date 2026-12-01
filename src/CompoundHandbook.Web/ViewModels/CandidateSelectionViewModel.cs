/*
CandidateSelectionViewModel represents the Web-layer presentation model used
when the Compound Handbook needs to support candidate selection.

Chemical resolution may sometimes produce more than one possible chemical
entity for the user's input.

When that occurs, the Compound Handbook web page can use this ViewModel as
part of the candidate-selection presentation workflow.

According to the current Web UML, the architectural relationship is that the
CompoundHandbookPage uses CandidateSelectionViewModel.

The CompoundHandbookPage also depends on ISelectChemicalCandidateUseCase
for performing the actual candidate-selection continuation.

Therefore, CandidateSelectionViewModel belongs to the presentation layer,
while the candidate-selection workflow itself remains in the Application layer.

The current Web UML identifies CandidateSelectionViewModel as a class but does
not define any properties or methods for it.

For that reason, this implementation deliberately does not introduce members
that are not currently specified by the architecture.
*/

/*
CandidateSelectionViewModel is currently an empty presentation model. This is intentional.
The Web UML defines the class 'CandidateSelectionViewModel' and shows that 'CompoundHandbookPage'
uses it. However, unlike CompoundHandbookViewModel, the UML does not currently specify attributes
such as 'CandidateEntityId', 'RequestedOperations', and 'RequestedProperties'. Although such properties 
might eventually be useful, adding them now would mean extending the architecture beyond what the UML
currently defines.

The actual candidate-selection request already belongs to the Application layer thriugh 'SelectChemicalCandidateRequest'
and the operation itself is exposed through 'ISelectChemicalCandidateUseCase'. Therefore, this class remains minimal until 
the Web architecture explicitly defines the presentation state it must contain.
*/

namespace CompoundHandbook.Web.ViewModels
{
    /*
    CandidateSelectionViewModel represents the Web presentation model for the
    candidate-selection portion of the Compound Handbook interface.

    No members are currently defined because the Web UML does not specify any.
    */
    public sealed class CandidateSelectionViewModel 
    {
        
    }
}