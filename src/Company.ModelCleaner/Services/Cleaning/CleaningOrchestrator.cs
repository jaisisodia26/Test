using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Company.ModelCleaner.Models;

namespace Company.ModelCleaner.Services.Cleaning;

public sealed class CleaningOrchestrator
{
    public CleaningReport Run(Document document, CleanOptions options)
    {
        var report = new CleaningReport();

        if (options.NormalizeViewNames)
        {
            report.ViewNamesNormalized = NormalizeViewNames(document);
        }

        if (options.NormalizeSheetNames)
        {
            report.SheetNamesNormalized = NormalizeSheetNames(document);
        }

        if (options.RemoveImportedCadFiles)
        {
            report.ImportedCadFilesRemoved = RemoveImportedCadFiles(document);
        }

        if (options.DeleteUnplacedNonTemplateViews)
        {
            report.UnplacedViewsDeleted = DeleteUnplacedNonTemplateViews(document);
        }

        return report;
    }

    private static int NormalizeViewNames(Document document)
    {
        int renamed = 0;

        using var transaction = new Transaction(document, "Normalize View Names");
        transaction.Start();

        var views = new FilteredElementCollector(document)
            .OfClass(typeof(View))
            .Cast<View>()
            .Where(v => !v.IsTemplate && IsRenameableView(v));

        foreach (View view in views)
        {
            string normalizedName = NormalizeSpacing(view.Name);
            if (normalizedName == view.Name)
            {
                continue;
            }

            try
            {
                view.Name = normalizedName;
                renamed++;
            }
            catch
            {
                // Skip names that violate unique naming constraints.
            }
        }

        transaction.Commit();
        return renamed;
    }

    private static int NormalizeSheetNames(Document document)
    {
        int renamed = 0;

        using var transaction = new Transaction(document, "Normalize Sheet Names");
        transaction.Start();

        var sheets = new FilteredElementCollector(document)
            .OfClass(typeof(ViewSheet))
            .Cast<ViewSheet>();

        foreach (ViewSheet sheet in sheets)
        {
            string normalizedName = NormalizeSpacing(sheet.Name);
            if (normalizedName == sheet.Name)
            {
                continue;
            }

            try
            {
                sheet.Name = normalizedName;
                renamed++;
            }
            catch
            {
                // Skip if invalid for this model's naming convention constraints.
            }
        }

        transaction.Commit();
        return renamed;
    }

    private static int RemoveImportedCadFiles(Document document)
    {
        using var transaction = new Transaction(document, "Remove Imported CAD Files");
        transaction.Start();

        var imports = new FilteredElementCollector(document)
            .OfClass(typeof(ImportInstance))
            .Cast<ImportInstance>()
            .Where(i => !i.IsLinked)
            .ToList();

        var ids = imports.Select(i => i.Id).ToList();
        ICollection<ElementId> deleted = ids.Count == 0
            ? Array.Empty<ElementId>()
            : document.Delete(ids);

        transaction.Commit();
        return deleted.Count > 0 ? imports.Count : 0;
    }

    private static int DeleteUnplacedNonTemplateViews(Document document)
    {
        using var transaction = new Transaction(document, "Delete Unplaced Views");
        transaction.Start();

        var placedViewIds = new FilteredElementCollector(document)
            .OfClass(typeof(Viewport))
            .Cast<Viewport>()
            .Select(vp => vp.ViewId)
            .ToHashSet();

        var viewIdsToDelete = new FilteredElementCollector(document)
            .OfClass(typeof(View))
            .Cast<View>()
            .Where(v => !v.IsTemplate)
            .Where(IsCandidateForDeletion)
            .Where(v => !placedViewIds.Contains(v.Id))
            .Select(v => v.Id)
            .ToList();

        if (viewIdsToDelete.Count == 0)
        {
            transaction.RollBack();
            return 0;
        }

        ICollection<ElementId> deleted = document.Delete(viewIdsToDelete);

        transaction.Commit();
        return deleted.Count > 0 ? viewIdsToDelete.Count : 0;
    }

    private static bool IsRenameableView(View view)
    {
        return view.ViewType != ViewType.ProjectBrowser
               && view.ViewType != ViewType.SystemBrowser
               && view.ViewType != ViewType.Internal;
    }

    private static bool IsCandidateForDeletion(View view)
    {
        return view.ViewType is ViewType.FloorPlan
            or ViewType.CeilingPlan
            or ViewType.ThreeD
            or ViewType.DraftingView
            or ViewType.EngineeringPlan
            or ViewType.AreaPlan
            or ViewType.Section
            or ViewType.Detail;
    }

    private static string NormalizeSpacing(string value)
    {
        string trimmed = value.Trim();

        while (trimmed.Contains("  "))
        {
            trimmed = trimmed.Replace("  ", " ");
        }

        return trimmed;
    }
}
