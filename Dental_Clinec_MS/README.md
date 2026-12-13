 <div align="center">

# 🦷 Smart Dental Clinic Management System

**Hawler Computer Institute — Stage 5** · **12-week project framework**

Interactive odontogram · Risk-aware scheduling · Appointment auditing · SQLite persistence

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![C# 12](https://img.shields.io/badge/C%23-12.0-239120)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQLite](https://img.shields.io/badge/SQLite-Local_DB-003B57?logo=sqlite)](https://www.sqlite.org/)
[![GitHub repository](https://img.shields.io/badge/GitHub-Repository-181717?logo=github)](https://github.com/Zkri-Saber/Dental_Clinec_MS)
[![License](https://img.shields.io/badge/License-MIT-blue)](LICENSE)

</div>

`Dental_Clinec_MS` is a C#/.NET student project for managing dental charts, appointments, and audit records. The proposed architecture separates clinic logic from the user interface and stores records in SQLite (`clinic.db`). The same services can support a console application, a desktop interface (WPF, WinForms, or MAUI), or a web interface (Blazor or ASP.NET Core).

## Quick navigation

- [Team ownership](#team-ownership)
- [Core modules and features](#core-modules-and-features)
- [Screen and module previews](#screen-and-module-previews)
- [Architecture and repository structure](#architecture-and-repository-structure)
- [Database layer](#database-layer)
- [12-week project roadmap](#12-week-project-roadmap)
- [Getting started](#getting-started)
- [Running tests](#running-tests)
- [Weekly workflow and contributing](#weekly-workflow-and-contributing)

## Team ownership

| Member | Module | Responsibilities |
| --- | --- | --- |
| Sana | Interactive tooth chart | Tooth selection, clinical findings, chart history, and patient record isolation |
| Zaytun | Risk-aware scheduling | Bookings, daily schedules, dentist and chair conflicts, and priority rules |
| Aland | Appointment audit log | Append-only events, successful booking records, and searches by appointment, user, or time |
| Supervisor | Review and approval | Approve workflows and the schema, verify a fresh clone, track defects, and assess the final release |

## Core modules and features

The following requirements define what the team will demonstrate.

### Interactive odontogram · Sana

- Select a tooth using FDI or Universal numbering and record the numbering system with the tooth identifier.
- Record findings and treatment states such as caries, crowns, root canals, missing teeth, and implants.
- Reload the history for the selected patient and tooth. Cancelling an edit preserves earlier entries.

### Risk-aware scheduling · Zaytun

- Check dentist and chair availability, detect overlapping appointments, and allow back-to-back visits.
- Handle cancellations, reload the daily schedule, and apply supervisor-approved priority rules to fictional risk flags such as no-show history.

### Appointment audit log · Aland

- Record the audit event ID, appointment ID, actor, action, outcome, and UTC timestamp. Allow searches by appointment, actor, or time range.
- Record a successful booking and its `AppointmentCreated` entry in the same database transaction. A rejected booking must produce zero successful creation entries.
- Keep the event history append-only. Tamper detection is a separate design goal that requires a verification mechanism and a test demonstrating detection of an altered record.

### Extended capabilities

- **Operations dashboard.** Display appointments, chair occupancy, queues, and daily revenue.
- **Billing and sterilization.** Track treatment costs, installments, and autoclave cycles.
- **Role-based access.** Define permissions for administrators, dentists, and receptionists.

## Screen and module previews

<details open>
<summary><strong>Main operations dashboard</strong></summary>

![Dashboard preview showing daily clinic operations](assets/dashboard-preview.png)

Daily appointments, chair occupancy, waiting patients, revenue, dentist availability, and activity alerts.

</details>

<details>
<summary><strong>Interactive odontogram and treatment charting</strong></summary>

![Odontogram and treatment chart preview](assets/f1.jpg)

Tooth selection, findings, clinical notes, and treatment timelines.

</details>

<details>
<summary><strong>Appointment scheduler and risk analytics</strong></summary>

![Appointment scheduler preview](assets/f2.jpg)

Weekly chair schedules, appointment conflicts, no-show indicators, and available slots.

</details>

<details>
<summary><strong>Invoicing, costing, and sterilization audit</strong></summary>

![Invoice and sterilization audit preview](assets/f3.jpg)

Itemized billing, installments, and autoclave cycle logs.

</details>

<details>
<summary><strong>Clinic analytics, access control, and audit trail</strong></summary>

![Clinic analytics and activity log preview](assets/f4.jpg)

Revenue, chair utilization, role-based permissions, and timestamped activity records.

</details>

## Architecture and repository structure

The diagram shows the planned application modules and their shared dependencies.

```mermaid
flowchart TD
    App["DentalClinic.App"]
    subgraph Modules["Feature modules"]
        Tooth["DentalClinic.ToothChart"]
        Schedule["DentalClinic.Scheduling"]
        Audit["DentalClinic.AuditLog"]
    end
    Core["DentalClinic.Core"]
    Data["DentalClinic.Data"]
    DB[("SQLite · clinic.db")]
    App --> Tooth
    App --> Schedule
    App --> Audit
    Tooth --> Core
    Schedule --> Core
    Audit --> Core
    Tooth --> Data
    Schedule --> Data
    Audit --> Data
    Data --> DB
```

Proposed repository layout

```text
Dental_Clinec_MS/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   └── pull_request_template.md
├── assets/                      # Dashboard and module previews
├── docs/                        # Workflows, schema, and user guides
├── src/
│   ├── DentalClinic.sln
│   ├── DentalClinic.Core/       # Shared IDs, models, and contracts
│   ├── DentalClinic.ToothChart/  # Tooth chart service and state models
│   ├── DentalClinic.Scheduling/ # Conflict detection and priority rules
│   ├── DentalClinic.AuditLog/   # Event recording and queries
│   ├── DentalClinic.Data/       # SQLite access, migrations, and seed data
│   └── DentalClinic.App/        # Entry point and user interface
├── tests/
│   └── DentalClinic.Tests/      # xUnit unit and integration tests
├── data/
│   └── sample-records.json      # Fictional demonstration records
├── .gitignore
└── README.md
```

## Database layer

Use SQLite for the project database. Link tooth findings to a patient and a tooth, appointments to their dentist and time interval, and audit events to the appointment they describe. Store the time a user saved a booking separately from the scheduled visit time. Use fictional records in demonstrations and tests.

## 12-week project roadmap

| Week | Team deliverable | Supervisor check |
| --- | --- | --- |
| 1 | Document charting, scheduling, and auditing | Review three workflow pull requests |
| 2 | Agree on shared identifiers, fields, and test cases | Trace one fictional booking through the design |
| 3 | Build the C# starter, feature screens, and storage | Run the shared application |
| 4 | Verify setup from a fresh clone on each student’s computer | All three students can launch the app |
| 5 | Connect tooth selection, booking, and audit creation | Match a saved booking to its event |
| 6 | Persist and reload chart, schedule, and audit records | Retrieve the records after a restart |
| 7 | Handle cancellation, conflicts, and priority | Test overlapping and adjacent appointments |
| 8 | Demonstrate a complete patient visit | Follow one visit across all three modules |
| 9 | Test edge cases and report reproducible defects | Review expected and actual results |
| 10 | Fix defects and repeat failed tests | Verify each correction with a peer |
| 11 | Write user guides and rehearse from a fresh clone | A teammate follows the README independently |
| 12 | Present and deliver the release | Assess each contribution and the complete workflow |

## Getting started

Install Git and the .NET 8 SDK. Clone the repository and open the folder in VS Code.

```shell
git clone https://github.com/Zkri-Saber/Dental_Clinec_MS.git
cd Dental_Clinec_MS
code .
```

Once the solution and application project are available in the layout above, run these commands from the repository root.

```shell
dotnet restore src/DentalClinic.sln
dotnet build src/DentalClinic.sln
dotnet run --project src/DentalClinic.App
```

## Running tests

Once the xUnit project is in place, run it from the repository root.

```shell
dotnet test tests/DentalClinic.Tests
```

Include tests for patient isolation, cancelled edits, overlapping visits, adjacent visits, and audit consistency. For example, book a dentist from 09:00 to 09:30. A second booking from 09:15 to 09:45 should be rejected. A booking starting at 09:30 should succeed if the dentist and chair are available.

## Weekly workflow and contributing

1. Claim an issue and describe how a reviewer can verify the result.
2. Work on the task branch in VS Code. The initial documentation branches are `odontogram-plan` for Sana, `scheduling-plan` for Zaytun, and `audit-plan` for Aland.
3. Commit the change, push the branch, and open a pull request into `main`. Include the issue number and the steps used to test the change.
4. Request peer review. Zaytun reviews Sana’s work, Aland reviews Zaytun’s, and Sana reviews Aland’s.
5. Demonstrate the result to the supervisor and merge the approved pull request.
