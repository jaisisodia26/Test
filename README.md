# Company Model Cleaner (Revit Add-in)

This repository contains a complete C# Revit add-in scaffold that runs model-cleaning rules aligned to company standards.

## What it does

The `Clean Model` command currently includes:

- View name normalization (trim + collapse double spaces)
- Sheet name normalization (trim + collapse double spaces)
- Removal of non-linked imported CAD instances
- Deletion of unplaced non-template views (plan/section/detail/drafting/3D etc.)
- Cleanup summary dialog reporting all actions taken

## Project layout

- `src/Company.ModelCleaner/App.cs` - Revit ribbon application entry point
- `src/Company.ModelCleaner/Commands/CleanModelCommand.cs` - Button command entry point
- `src/Company.ModelCleaner/Models/CleanOptions.cs` - Cleanup toggles
- `src/Company.ModelCleaner/Services/Cleaning/CleaningOrchestrator.cs` - Rule execution logic
- `src/Company.ModelCleaner/Services/Cleaning/CleaningReport.cs` - Report model + summary formatting
- `src/Company.ModelCleaner/UI/CleanOptionsDialog.cs` - Placeholder for a future WPF options UI
- `Company.ModelCleaner.addin` - Add-in manifest template

## Build notes

Revit requires references to `RevitAPI.dll` and `RevitAPIUI.dll`. The `.csproj` uses `$(REVIT_API_PATH)`.

Example build command (set path to your Revit version):

```powershell
$env:REVIT_API_PATH = 'C:\Program Files\Autodesk\Revit 2024'
dotnet build .\src\Company.ModelCleaner\Company.ModelCleaner.csproj -c Release
```

## Deploy

1. Update `Company.ModelCleaner.addin` assembly path to your built DLL location.
2. Copy `.addin` file to:
   - `%ProgramData%\Autodesk\Revit\Addins\2024\` (all users), or
   - `%AppData%\Autodesk\Revit\Addins\2024\` (current user).
3. Copy built DLL to the path referenced by the manifest.

## Next steps to match your Dynamo rules exactly

- Map each Dynamo node group into one dedicated C# cleaning rule class.
- Add a WPF options window for rule-by-rule toggles.
- Add CSV/JSON audit export for QA tracking.
- Add unit/integration tests for naming/parameter standards.
