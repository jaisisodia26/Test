using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Company.ModelCleaner.Services.Cleaning;
using Company.ModelCleaner.UI;

namespace Company.ModelCleaner.Commands;

[Transaction(TransactionMode.Manual)]
public class CleanModelCommand : IExternalCommand
{
    public Result Execute(
        ExternalCommandData commandData,
        ref string message,
        ElementSet elements)
    {
        UIDocument uiDocument = commandData.Application.ActiveUIDocument;
        Document document = uiDocument.Document;

        var options = CleanOptionsDialog.GetDefaultOptions();

        var orchestrator = new CleaningOrchestrator();
        CleaningReport report;

        using (var transactionGroup = new TransactionGroup(document, "Company Model Cleaner"))
        {
            transactionGroup.Start();
            report = orchestrator.Run(document, options);
            transactionGroup.Assimilate();
        }

        TaskDialog.Show(
            "Model Cleaner",
            report.ToMultilineSummary());

        return Result.Succeeded;
    }
}
