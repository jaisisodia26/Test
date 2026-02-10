using System;
using Autodesk.Revit.UI;

namespace Company.ModelCleaner;

public class App : IExternalApplication
{
    private const string TabName = "Company Tools";
    private const string PanelName = "QA-QC";

    public Result OnStartup(UIControlledApplication application)
    {
        TryCreateRibbon(application);
        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        return Result.Succeeded;
    }

    private static void TryCreateRibbon(UIControlledApplication app)
    {
        try
        {
            app.CreateRibbonTab(TabName);
        }
        catch
        {
            // Tab already exists, safe to continue.
        }

        RibbonPanel panel = app.CreateRibbonPanel(TabName, PanelName);

        string assemblyPath = typeof(App).Assembly.Location;
        var cleanButtonData = new PushButtonData(
            "CompanyModelCleaner.CleanModel",
            "Clean\nModel",
            assemblyPath,
            "Company.ModelCleaner.Commands.CleanModelCommand");

        PushButton cleanButton = panel.AddItem(cleanButtonData) as PushButton
            ?? throw new InvalidOperationException("Failed to add Clean Model button.");

        cleanButton.ToolTip = "Runs company model cleaning rules and reports all actions taken.";
    }
}
