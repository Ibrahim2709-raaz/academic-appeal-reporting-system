# AppealFlow architecture

## Overview

AppealFlow is a local Windows Forms application organized around a single serialized `AppealCase`. The same case file advances through every role instead of creating unrelated files for each stage.

```mermaid
flowchart TB
    UI[WinForms UI]
    AUTH[Authentication and AppSession]
    ACCESS[AppealAccess]
    MODEL[AppealCase]
    FILES[AppealFileService]
    JSON[(Appeal JSON files)]
    PY[Python keyword search]

    UI --> AUTH
    UI --> ACCESS
    UI --> MODEL
    UI --> FILES
    FILES --> JSON
    UI --> PY
    PY --> JSON
```

## Main components

### Domain model

`AppealCase.cs` contains the case identity, student/course data, current stage, stage responses and statuses, submission timestamps, attachment metadata, and activity history.

`AppealStage` is an ordered state value:

```text
Student → Instructor → Chair → Dean → Completed
```

### Persistence

`AppealFileService` serializes an `AppealCase` to indented JSON and deserializes it when reopened. It also enumerates case files, records activity, and copies supporting documents into a case-specific attachment directory.

### Authentication and authorization

`AuthenticationService` creates and verifies local demonstration accounts. Password verification uses PBKDF2 with SHA-256, a per-account salt, and fixed-time hash comparison.

`AppSession` holds the signed-in account for the current process. `AppealAccess` combines the role, current stage, and case assignment/ownership to decide whether a case may be opened. Each restricted form performs another role check rather than relying only on hidden portal buttons.

This is defense in depth within the desktop process, but it is not a trusted server-side security boundary.

### Stage locking

On submission, a form:

1. Validates required input.
2. Copies UI values into the case model.
3. Records a submission timestamp and activity entry.
4. Advances `CurrentStage`.
5. Saves the case JSON.
6. Disables editing in the completed stage.

When reopened, each form calculates editability from the authenticated role, case ownership/assignment, and exact active stage. Prior-stage data remains visible through read-only controls.

### Python search

`KeywordSearchForm` invokes `PythonRunner`, which starts `Python/script.py` with three arguments: appeal directory, keyword, and reviewer role.

The Python process scans top-level JSON files and returns a JSON array to standard output. Results include case ID, student, filename, property location, and a surrounding snippet. Chair and Dean searches use different allowed-field lists so future-stage content is not included.

## Data locations

Default appeal directory:

```text
%USERPROFILE%\Documents\Appeal Reporting System\Appeals
```

Local demonstration accounts:

```text
%LOCALAPPDATA%\AppealReportingSystem\users.json
```

These runtime files are intentionally excluded from source control.

## Architectural limitations

- UI event handlers currently coordinate domain and persistence operations directly.
- JSON persistence has no transactions, concurrency control, schema versioning, or tamper protection.
- Authentication is local and demonstration-only.
- Python startup depends on a configured executable path.
- Most workflow logic currently requires extracting testable services from WinForms classes.

## Evolution path

1. Introduce application services for stage transitions and authorization.
2. Add xUnit tests around those services.
3. Replace JSON with SQLite and explicit migrations.
4. Add a repository interface so persistence can be substituted in tests.
5. Move production authentication to an institutional identity provider.
6. Package the application with a supported search runtime and installer.
