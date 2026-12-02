# Dental Clinic Management System (`Dental_Clinec_MS`)

**Hawler Computer Institute — Stage 5**  
**12-Week Project Framework** · **C# and .NET** · **GitHub and VS Code** · **SQLite Persistence**

A modular C# / .NET application for managing dental clinic workflows—combining an **Interactive Tooth Chart**, **Risk-Aware Scheduling**, **Appointment Audit Logging**, **Local SQLite Persistence**, and **Supervisor Review & Approval**.

---

## Table of Contents

- [Team Ownership & Responsibilities](#team-ownership--responsibilities)
- [Core Modules & Capabilities](#core-modules--capabilities)
- [Architecture & Repository Structure](#architecture--repository-structure)
- [Database Layer (SQLite)](#database-layer-sqlite)
- [Weekly GitHub Workflow](#weekly-github-workflow)
- [12-Week Project Roadmap](#12-week-project-roadmap)
- [Getting Started (Fresh Clone Setup)](#getting-started-fresh-clone-setup)
- [Running Tests](#running-tests)
- [Documentation & Guides](#documentation--guides)
- [Contributing & Branching](#contributing--branching)

---

## Team Ownership & Responsibilities

| Role / Member | Module / Focus | Core Responsibilities |
| :--- | :--- | :--- |
| **Sana** | **Interactive Tooth Chart** | Tooth selection, clinical findings/states, tooth chart history, and patient record isolation. |
| **Zaytun** | **Risk-Aware Scheduling** | Appointment creation, daily schedule loading/saving, priority & conflict/overlap rules, and cancellations. |
| **Aland** | **Appointment Audit Log** | Append-only audit events for valid actions, preventing success logs on rejected bookings, and querying by appointment ID, actor, or timestamp. |
| **Supervisor** | **Review, QA & Approval** | Workflow & schema sign-off, fresh-clone build verification, defect tracking, peer review of fixes, and final release approval. |

---

## Core Modules & Capabilities

1. **Interactive Tooth Chart (`DentalClinic.ToothChart` — Sana)**
   - Select teeth and record clinical findings/conditions per patient.
   - Maintain historical tooth chart records and ensure strict patient data isolation.
   - Save and reload tooth chart history across application restarts.

2. **Risk-Aware Scheduling (`DentalClinic.Scheduling` — Zaytun)**
   - Create appointments, view daily schedules, and handle cancellations.
   - Evaluate time slots, priority levels, and overlapping/back-to-back booking conflicts.
   - Save and reload daily schedules reliably.

3. **Appointment Audit Log (`DentalClinic.AuditLog` — Aland)**
   - Record audit entries (`AuditEventId`, `AppointmentId`, actor/user, action, timestamp, outcome) for valid state changes.
   - Guarantee that rejected or invalid booking attempts do not produce false-positive success audit entries.
   - Query audit events by `AppointmentId`, user/actor, or time range.

4. **SQLite Persistence (`DentalClinic.Data`)**
   - Stores patients, tooth findings/chart history, appointments, and audit events in a local SQLite database file (`clinic.db`) with seed support for development and demos.

---

## Architecture & Repository Structure

```text
Dental_Clinec_MS/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   │   ├── feature-task.md
│   │   └── defect-report.md
│   └── pull_request_template.md
├── docs/
│   ├── architecture.md
│   ├── database-schema.md
│   ├── roadmap-12-week.md
│   ├── schemas-and-ids.md
│   ├── workflows/
│   │   ├── tooth-chart.md
│   │   ├── scheduling.md
│   │   └── audit-log.md
│   └── guides/
│       ├── tooth-chart-guide.md
│       ├── scheduling-guide.md
│       └── audit-log-guide.md
├── src/
│   ├── DentalClinic.sln
│   ├── DentalClinic.Core/
│   │   ├── DentalClinic.Core.csproj
│   │   ├── Ids/
│   │   │   ├── PatientId.cs
│   │   │   ├── AppointmentId.cs
│   │   │   └── AuditEventId.cs
│   │   ├── Models/
│   │   │   ├── Patient.cs
│   │   │   ├── ToothFinding.cs
│   │   │   ├── Appointment.cs
│   │   │   └── AuditEvent.cs
│   │   ├── Contracts/
│   │   │   ├── IToothChartService.cs
│   │   │   ├── ISchedulingService.cs
│   │   │   ├── IAuditLogService.cs
│   │   │   └── IUnitOfWork.cs
│   │   └── Common/
│   │       ├── OperationResult.cs
│   │       └── PriorityLevel.cs
│   ├── DentalClinic.ToothChart/
│   │   ├── DentalClinic.ToothChart.csproj
│   │   ├── Services/
│   │   │   └── ToothChartService.cs
│   │   └── Models/
│   │       └── ToothChartState.cs
│   ├── DentalClinic.Scheduling/
│   │   ├── DentalClinic.Scheduling.csproj
│   │   ├── Services/
│   │   │   └── SchedulingService.cs
│   │   └── Rules/
│   │       └── ConflictAndPriorityEvaluator.cs
│   ├── DentalClinic.AuditLog/
│   │   ├── DentalClinic.AuditLog.csproj
│   │   ├── Services/
│   │   │   └── AuditLogService.cs
│   │   └── Queries/
│   │       └── AuditTrailQuery.cs
│   ├── DentalClinic.Data/
│   │   ├── DentalClinic.Data.csproj
│   │   ├── ClinicDbContext.cs
│   │   ├── Repositories/
│   │   │   ├── ToothChartRepository.cs
│   │   │   ├── SchedulingRepository.cs
│   │   │   └── AuditLogRepository.cs
│   │   ├── Migrations/
│   │   └── Seed/
│   │       └── DbInitializer.cs
│   └── DentalClinic.App/
│       ├── DentalClinic.App.csproj
│       ├── Program.cs
│       └── UI/
│           ├── ToothChartView.cs
│           ├── SchedulingView.cs
│           └── AuditLogView.cs
├── tests/
│   └── DentalClinic.Tests/
│       ├── DentalClinic.Tests.csproj
│       ├── ToothChartTests.cs
│       ├── SchedulingConflictTests.cs
│       ├── AuditLogTests.cs
│       └── PersistenceAndWorkflowTests.cs
├── data/
│   └── sample-records.json
├── .gitignore
└── README.md