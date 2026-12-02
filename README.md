<div align="center">

# 🦷 Smart Dental Clinic Management System (`Dental_Clinec_MS`)

**Hawler Computer Institute — Stage 5** | **12-Week Project Framework**  
*Interactive Odontogram • Risk-Aware Scheduling • Compliance Auditing • SQLite Persistence*

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=for-the-badge&logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Database](https://img.shields.io/badge/SQLite-Local%20DB-003B57?style=for-the-badge&logo=sqlite)](https://www.sqlite.org/)
[![GitHub](https://img.shields.io/badge/GitHub-VS%20Code-181717?style=for-the-badge&logo=github)](https://github.com/Zkri-Saber/Dental_Clinec_MS)
[![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)](LICENSE)

</div>

---

![Dental Clinic Management System Dashboard Preview](assets/dashboard-preview.png)

Welcome to **`Dental_Clinec_MS`**! 👋 This is a modular **C# / .NET** management system built to streamline daily dental clinic operations. It separates core clinical logic from the UI so our team can run services via console, desktop (WPF/WinForms/MAUI), or web (Blazor/ASP.NET Core) backed by a lightweight **SQLite** database (`clinic.db`).

---

## 📑 Quick Navigation
- [👥 Team Ownership](#-team-ownership)
- [✨ Core Modules & Features](#-core-modules--features)
- [🖥️ Screen & Module Previews](#️-screen--module-previews)
- [🏗️ Architecture & Repository Structure](#️-architecture--repository-structure)
- [🗄️ Database Layer (SQLite)](#️-database-layer-sqlite)
- [🗓️ 12-Week Project Roadmap](#️-12-week-project-roadmap)
- [🚀 Getting Started](#-getting-started)
- [🧪 Running Tests](#-running-tests)
- [🤝 Weekly Workflow & Contributing](#-weekly-workflow--contributing)

---

## 👥 Team Ownership

| Member / Role | Module / Focus | Core Responsibilities |
| :--- | :--- | :--- |
| 🦷 **Sana** | **Interactive Tooth Chart** | Tooth selection, clinical findings/states, odontogram history, and patient record isolation. |
| 📅 **Zaytun** | **Risk-Aware Scheduling** | Appointment booking, daily schedule loading/saving, conflict/overlap rules, and priority handling. |
| 🛡️ **Aland** | **Appointment Audit Log** | Append-only audit events, blocking false success logs on rejected bookings, and querying by ID/actor/time. |
| 👨‍🏫 **Supervisor** | **Review, QA & Approval** | Workflow & schema sign-off, fresh-clone verification, defect tracking, peer review, and final release approval. |

---

## ✨ Core Modules & Features

### 1. 🦷 Interactive Odontogram & Tooth Chart (`DentalClinic.ToothChart` — *Sana*)
- **Tooth-by-Tooth Charting:** Select teeth (FDI / Universal numbering) and record clinical findings (Caries, Crown, Root Canal, Missing, Implant).
- **History & Isolation:** Save and reload versioned tooth chart history across restarts with strict patient data isolation.

### 2. 📅 Risk-Aware Scheduling (`DentalClinic.Scheduling` — *Zaytun*)
- **Smart Conflict Detection:** Evaluates time slots, chair/dentist overlaps, back-to-back visits, and cancellations.
- **Priority & Risk Rules:** Handles patient priority levels, risk flags (e.g., medical history/no-show risk), and reliable daily schedule persistence.

### 3. 🛡️ Compliance & Appointment Audit Log (`DentalClinic.AuditLog` — *Aland*)
- **Tamper-Evident Tracking:** Records `AuditEventId`, `AppointmentId`, actor, action, outcome, and UTC timestamp for valid state changes.
- **Strict Integrity:** Guarantees rejected or invalid bookings never create false-positive success entries.
- **Fast Search:** Query audit trails by `AppointmentId`, user/actor, or time range.

### 4. 📊 Clinic Operations & Governance *(Extended Capabilities)*
- **Operations Dashboard:** Live view of daily appointments, chair occupancy, waiting queues, and daily revenue.
- **Billing & Sterilization:** Itemized treatment plan costing, installments, and autoclave sterilization cycle logs.
- **Role-Based Access (RBAC):** Permissions tailored for `Admin`, `Dentist`, and `Receptionist`.

---

## 🖥️ Screen & Module Previews

<details open>
<summary><b>📊 1. Main Operations Dashboard</b> (Click to expand/collapse)</summary>
<br>
<img src="assets/dashboard-preview.png" alt="Main Operations Dashboard" width="100%">
<p>Tracks daily appointments, chair occupancy, waiting patients, daily revenue, dentist availability, and live activity alerts.</p>
</details>

<details>
<summary><b>🦷 2. Interactive Odontogram & Treatment Charting</b> (Click to expand/collapse)</summary>
<br>
<img src="assets/f1.jpg" alt="Interactive 3D Dental Odontogram" width="100%">
<p>Interactive tooth map for charting caries, crowns, root canals, and implants alongside clinical notes and treatment timelines.</p>
</details>

<details>
<summary><b>📅 3. Smart Appointment Scheduler & Risk Analytics</b> (Click to expand/collapse)</summary>
<br>
<img src="assets/f2.jpg" alt="Smart Appointment Scheduler" width="100%">
<p>Multi-chair weekly schedule grid with automated conflict resolution, no-show risk indicators, and open-slot optimization.</p>
</details>

<details>
<summary><b>🧾 4. Digital Invoice, Costing & Sterilization Audit</b> (Click to expand/collapse)</summary>
<br>
<img src="assets/f3.jpg" alt="Digital Invoice and Sterilization Audit" width="100%">
<p>Itemized billing and installment tracking paired with autoclave sterilization cycle compliance logs.</p>
</details>

<details>
<summary><b>🔐 5. Clinic Analytics, RBAC & Audit Trail</b> (Click to expand/collapse)</summary>
<br>
<img src="assets/f4.jpg" alt="Clinic Analytics and Audit Trail" width="100%">
<p>Revenue vs. chair utilization charts, role-based access control, and timestamped system activity logs.</p>
</details>

---

## 🏗️ Architecture & Repository Structure

```mermaid
flowchart LR
    UI["🖥️ DentalClinic.App<br/>(UI / CLI / Workflows)"]

    subgraph Modules["🧩 Feature Modules"]
        TC["🦷 DentalClinic.ToothChart<br/>(Sana)"]
        SC["📅 DentalClinic.Scheduling<br/>(Zaytun)"]
        AL["🛡️ DentalClinic.AuditLog<br/>(Aland)"]
    end

    CORE["📦 DentalClinic.Core<br/>(Shared IDs, Models, Contracts)"]
    DB[("🗄️ DentalClinic.Data<br/>SQLite: clinic.db")]

    UI --> TC & SC & AL
    TC & SC & AL --> CORE
    TC & SC & AL --> DB

    Dental_Clinec_MS/
├── .github/
│   ├── ISSUE_TEMPLATE/         # Feature & defect report templates
│   └── pull_request_template.md
├── assets/                     # UI previews (dashboard-preview.png, f1.jpg - f4.jpg)
├── docs/                       # Architecture, DB schema, workflows & user guides
├── src/
│   ├── DentalClinic.sln
│   ├── DentalClinic.Core/      # Shared IDs, Models, Contracts, OperationResult
│   ├── DentalClinic.ToothChart/# ToothChartService & state models (Sana)
│   ├── DentalClinic.Scheduling/# SchedulingService & Conflict/Priority rules (Zaytun)
│   ├── DentalClinic.AuditLog/  # AuditLogService & AuditTrailQuery (Aland)
│   ├── DentalClinic.Data/      # ClinicDbContext, SQLite Repositories, Migrations & Seed
│   └── DentalClinic.App/       # Program.cs & UI Views
├── tests/
│   └── DentalClinic.Tests/     # Unit & Integration Tests (xUnit)
├── data/
│   └── sample-records.json
├── .gitignore
└── README.md