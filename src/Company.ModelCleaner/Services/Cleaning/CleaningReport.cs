using System.Text;

namespace Company.ModelCleaner.Services.Cleaning;

public sealed class CleaningReport
{
    public int ViewNamesNormalized { get; set; }
    public int SheetNamesNormalized { get; set; }
    public int ImportedCadFilesRemoved { get; set; }
    public int UnplacedViewsDeleted { get; set; }

    public string ToMultilineSummary()
    {
        var builder = new StringBuilder();
        builder.AppendLine("Company model cleaning completed.");
        builder.AppendLine();
        builder.AppendLine($"View names normalized: {ViewNamesNormalized}");
        builder.AppendLine($"Sheet names normalized: {SheetNamesNormalized}");
        builder.AppendLine($"Imported CAD files removed: {ImportedCadFilesRemoved}");
        builder.AppendLine($"Unplaced views deleted: {UnplacedViewsDeleted}");

        return builder.ToString();
    }
}
