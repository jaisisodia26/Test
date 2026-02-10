namespace Company.ModelCleaner.Models;

public sealed class CleanOptions
{
    public bool NormalizeViewNames { get; init; } = true;
    public bool NormalizeSheetNames { get; init; } = true;
    public bool RemoveImportedCadFiles { get; init; } = true;
    public bool DeleteUnplacedNonTemplateViews { get; init; } = true;
}
