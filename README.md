# Academic Appeal Reporting System

A Windows desktop application that models a multi-stage academic appeal workflow. It was developed as a Programming Methods course project to demonstrate object-oriented design, event-driven user interfaces, role-based workflows, validation, file persistence, and integration between C# and Python.

> This is an educational prototype, not an official institutional system. The bundled accounts and credentials are demo data only, and the application stores information locally in JSON files.

## Features

- Role-based sign-in for students, instructors, chairs, deans, and administrators
- PBKDF2-SHA256 password verification for the bundled demonstration accounts
- Student appeal creation, field validation, draft saving, submission, and attachments
- Staged review workflow: Student → Instructor → Chair → Dean → Completed
- Access rules that restrict cases by user, assignment, and workflow stage
- Reviewer responses, decisions, attachments, timestamps, and activity history
- Administration dashboard with case totals and stage summaries
- Python-assisted keyword search across locally stored appeal records
- Human-readable JSON persistence with duplicate-safe attachment storage

## Technology

- C# and Windows Forms
- .NET 10 for Windows
- `System.Text.Json`
- Python 3
- Visual Studio solution format (`.slnx`)

## Project structure

```text
WinFormsApp1/
├── AppealCase.cs                 # Domain model and workflow stages
├── AppealCaseService.cs          # JSON persistence and attachment handling
├── Forms/
│   ├── AuthenticationService.cs  # Demo accounts and password verification
│   ├── LoginForm.cs              # Sign-in entry point
│   ├── CasePortalForm.cs         # Role-specific navigation
│   ├── Form1.cs                  # Student appeal form
│   ├── *ReviewForm.cs            # Instructor, chair, and dean reviews
│   ├── AdministrationDashboardForm.cs
│   ├── KeywordSearchForm.cs
│   └── PythonRunner.cs
└── Python/script.py              # Case keyword-search helper
```

## Requirements

- Windows 10 or later
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), or Visual Studio with the .NET desktop development workload
- Python 3 available as `python` on `PATH`

If Python is installed elsewhere, set `PYTHON_EXECUTABLE` to the full executable path before starting the application.

## Run locally

```powershell
git clone https://github.com/Ibrahim2709-raaz/academic-appeal-reporting-system.git
cd academic-appeal-reporting-system
dotnet restore .\WinFormsApp1.slnx
dotnet run --project .\WinFormsApp1\WinFormsApp1.csproj
```

You can also open `WinFormsApp1.slnx` in Visual Studio and press `F5`.

## Demo accounts

| Role | Username | Password |
| --- | --- | --- |
| Student | `student1` | `Student123!` |
| Instructor | `instructor1` | `Instructor123!` |
| Chair | `chair1` | `Chair123!` |
| Dean | `dean1` | `Dean123!` |
| Administrator | `admin1` | `Admin123!` |

These credentials are intentionally public and must never be used in a production deployment.

## Local data

The application creates local data only when it runs:

- Accounts: `%LOCALAPPDATA%\AppealReportingSystem\users.json`
- Appeals and attachments: `%USERPROFILE%\Documents\Appeal Reporting System\Appeals`

No real student information is included in this repository. Use fictional data when demonstrating the project.

## Verification

The repository is checked with:

```powershell
dotnet build .\WinFormsApp1.slnx --configuration Release
python -m py_compile .\WinFormsApp1\Python\script.py
```

The latest local verification completed with zero build warnings and zero build errors.

## Design limitations

- Persistence is file-based and intended for a single-machine demonstration.
- Demo accounts are generated locally from fixed password hashes.
- Authorization illustrates workflow boundaries but is not a substitute for production identity and access management.
- The Python helper performs local text search; it is not a search service or analytics platform.
- The project currently has build verification but no automated unit-test suite.
