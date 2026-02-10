using Company.ModelCleaner.Models;

namespace Company.ModelCleaner.UI;

public static class CleanOptionsDialog
{
    // Placeholder for a future WPF dialog.
    // For now, returns sensible defaults for fully automated cleanup.
    public static CleanOptions GetDefaultOptions()
    {
        return new CleanOptions
        {
            NormalizeViewNames = true,
            NormalizeSheetNames = true,
            RemoveImportedCadFiles = true,
            DeleteUnplacedNonTemplateViews = true
        };
    }
}
