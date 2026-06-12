# Morning SAVERS Desktop App

A lightweight offline Windows desktop app for tracking the Miracle Morning SAVERS routine.

## Features

- Native C# WinForms app targeting .NET 8.
- Works fully offline.
- Stores data locally as JSON in `%AppData%\MorningSavers`.
- Tracks Silence, Affirmations, Visualization, Exercise, Reading, and Scribing.
- Automatically creates a new daily record when the date changes.
- Preserves history and journal entries.
- Shows daily progress, percentage, current streak, longest streak, and total completed days.
- Includes a dashboard, sortable history screen, statistics screen, local journal notes, random local quotes, light/dark mode, and reminders.
- Optional Windows startup registration on first launch.

## Data Files

The app creates:

- `%AppData%\MorningSavers\settings.json`
- `%AppData%\MorningSavers\history.json`
- `%AppData%\MorningSavers\journal.json`

No database, network, login, or cloud service is used.

## Build

From this folder:

```powershell
dotnet build -c Release
```

The normal build executable will be created under:

```text
bin\Release\net8.0-windows\MorningSavers.exe
```

## Publish Single Executable

For a lightweight self-contained Windows executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```

Published output:

```text
bin\Release\net8.0-windows\win-x64\publish\MorningSavers.exe
```

If you already have the .NET 8 Desktop Runtime installed and want a smaller framework-dependent executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false
```

## Project Structure

```text
MorningSavers/
  Forms/
    MainForm.cs
  Models/
    AppSettings.cs
    DailyRecord.cs
    HabitCompletion.cs
    JournalEntry.cs
    SaverHabit.cs
    StatsSummary.cs
  Services/
    AppPaths.cs
    DataService.cs
    JsonFileStore.cs
    StartupService.cs
  Utilities/
    RoundedButton.cs
    Theme.cs
    ThemeManager.cs
  MorningSavers.csproj
  Program.cs
```
