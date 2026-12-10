# AppealFlow — Academic Appeal Reporting System

AppealFlow is a Windows desktop application for moving an academic appeal
through student, instructor, chair, and dean review stages. Each stage has a
role-based view, submission locking, saved case records, attachments, an
administration dashboard, and Python-assisted keyword search.

> Originally developed as a course project and expanded into a maintainable
> desktop application prototype.

## Current capabilities

- Role-aware login for Student, Instructor, Chair, Dean, and Administrator.
- Draft save/load and staged Student → Instructor → Chair → Dean workflow.
- Previous submissions become view-only after a stage is submitted.
- Local case persistence and managed attachment storage.
- Dashboard showing case progress.
- Python search across prior-stage text, including student names.
- Attachment extension, size, count, and path-safety validation.
- Python interpreter discovery, bounded output, cancellation, and timeout.
- Failed-login throttling and salted PBKDF2 password verification for the demo.

## Requirements

- Windows 10/11
- Visual Studio with the .NET desktop development workload
- .NET 10 SDK
- Python 3 (available as `python`, `python3`, or `py`)

## Run locally

```powershell
dotnet restore
dotnet build
dotnet run --project .\WinFormsApp1\WinFormsApp1.csproj
```

If Python is installed outside `PATH`, set an interpreter explicitly:

```powershell
$env:APPEAL_PYTHON_PATH = 'C:\Path\To\python.exe'
```

Case data is created under the current user's Documents folder. This is
convenient for a demonstration, but not appropriate for confidential records.
See [SECURITY.md](SECURITY.md).

<details>
<summary>Demo accounts</summary>

These accounts are for local demonstration only and must not be reused in a
real deployment:

| Role | Username | Password |
| --- | --- | --- |
| Student | `student1` | `Student123!` |
| Instructor | `instructor1` | `Instructor123!` |
| Chair | `chair1` | `Chair123!` |
| Dean | `dean1` | `Dean123!` |
| Administrator | `admin1` | `Admin123!` |
</details>

## Architecture

```text
WinForms UI → role/workflow services → local case storage
                         └────────────→ Python search worker
```

The next architectural milestone is SQLite with transactions and an
append-only audit table, followed by a server API and institutional SSO for
multi-user deployment.

## Quality checks

```powershell
dotnet format --verify-no-changes
dotnet build --configuration Release
```

GitHub Actions runs the build and publishes a Windows artifact on pushes and pull requests. Tagged
versions are published through GitHub Releases with a self-contained Windows
build.

## Roadmap

- [ ] SQLite repository, migrations, and concurrency checks
- [ ] Central workflow service and append-only audit log
- [ ] Explicit department assignments and scoped access
- [ ] PDF export, backups, and accessibility pass
- [ ] Self-contained installer/MSIX release
- [ ] ASP.NET Core API, encrypted storage, and university SSO

## License

MIT. See [LICENSE](LICENSE).
