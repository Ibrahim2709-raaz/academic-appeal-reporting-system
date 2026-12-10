# Contributing

## Development setup

1. Install Visual Studio with the .NET desktop development workload.
2. Install Python 3 and make `python` or `py` available on `PATH`.
3. Open `WinFormsApp1.slnx` and run the application.

The Python runner also accepts `APPEAL_PYTHON_PATH` when a specific interpreter
must be selected. `APPEAL_PYTHON_TIMEOUT_SECONDS` controls the search timeout.

## Before opening a pull request

```powershell
dotnet restore
dotnet build --configuration Release
```

Automated domain tests are the next milestone; the current CI gate builds and
publishes the desktop application while the workflow/storage refactor is in
progress.

Do not include generated files, local accounts, case records, attachments, or
real personal information in commits.
