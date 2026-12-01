/*
CompoundHandbookViewModel represents the presentation state used by the main
Compound Handbook web page.

The Web layer is responsible for receiving information from the user and
presenting the result produced by the Application layer.

According to the Web architecture, CompoundHandbookViewModel contains three
pieces of information. Those three pieces are InputText, InputKind, and Result.

InputText contains the chemical input entered by the user. InputKind identifies 
the type of chemical input supplied by the user. Result contains the AnalyzeChemicalResponse 
produced by the application's chemical-analysis workflow.

CompoundHandbookPage uses CompoundHandbookViewModel to show ChemicalInputKind and 
AnalyzeChemicalResponse.

The actual analysis is performed through IAnalyzeChemicalUseCase. 
Therefore, CompoundHandbookViewModel remains a presentation model rather than
containing parsing, resolution, validation, classification, calculation, 
property-retrieval, or structure-generation logic.
*/

/*
CompoundHandbookViewModel is a mutable Web presentation model.
This would be the first time that the class is going to have both
getters and setters. because the Web interface may populate or update
these values while processing user interaction.

The class contains 'string InputText', 'ChemicalInputKind InputKind', and
'AnalyzeChemicalResponse Result'

InputText stores the user's original chemical input.
InputKind provides a strongly typed description of that input using the
ChemicalInputKind enum.

Result stores the response returned by the existing Analyze Chemical
application workflow.

The ViewModel therefore acts as a simple presentation-state container between
the CompoundHandbookPage and the Application layer.

No additional properties are introduced because the current Web UML defines
these three members as the state of CompoundHandbookViewModel.
*/

using CompoundHandbook.Application;
using CompoundHandbook.Parsing;

namespace CompoundHandbook.Web.ViewModels
{
    // CompoundHandbookViewModel contains the presentation state required by the main Compound Handbook web page.
    public sealed class CompoundHandbookViewModel
    {
        /*
        InputText contains the chemical input supplied by the user.
        This property stores the input only.
        It does not parse or interpret the chemical information.
        */
        [System.ComponentModel.DataAnnotations.StringLength(256)]
        public string InputText { get; set; } = string.Empty;

        /*
        InputKind identifies the type of chemical input represented by
        InputText.

        The datatype is ChemicalInputKind, which belongs to the Parsing layer.

        The current architecture uses ChemicalInputKind values to distinguish
        the supported forms of chemical input.
        */
        public ChemicalInputKind InputKind { get; set; }

        /*
        Result contains the AnalyzeChemicalResponse produced by the
        application's Analyze Chemical workflow.
        
        (InputText + InputKind) -> IAnalyzeChemicalUseCase -> AnalyzeChemicalResponse -> Result

        The ViewModel stores the response so that the Web page can present the
        analysis result to the user.

        Before an analysis has been performed, no result may yet exist.
        Therefore, the property is nullable at the C# level while retaining
        the UML relationship.
        */
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public AnalyzeChemicalResponse? Result { get; set; }
    }
}