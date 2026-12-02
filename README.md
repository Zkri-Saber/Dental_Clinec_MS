# Dental Clinic Management System (`Dental_Clinec_MS`)

**Hawler Computer Institute — Stage 5**  
**12-Week Project Framework** · **C# and .NET** · **GitHub and VS Code** · **SQLite Persistence**

A modular C# / .NET management system for dental clinic operations—combining an **Interactive Tooth Chart** (Sana), **Risk-Aware Scheduling** (Zaytun), **Appointment Audit Logging** (Aland), **Local SQLite Persistence**, and **Supervisor Review & Approval**.

---

## Visual Overview & Diagrams

> **Note:** As a text/markdown assistant, I cannot generate or attach binary image files directly in chat. Below are clean visual diagrams (Mermaid + ASCII) you can render in GitHub/Markdown viewers, plus placeholders where you can link your own exported roadmap/architecture images (such as `docs/assets/12-week-roadmap.png` and `docs/assets/architecture-overview.png`).

### System Architecture & Data Flow

```mermaid
flowchart LR
    UI["DentalClinic.App<br/>(UI / CLI / Workflows)"]

    subgraph Modules["Feature Modules"]
        TC["DentalClinic.ToothChart<br/>(Sana — Tooth Chart)"]
        SC["DentalClinic.Scheduling<br/>(Zaytun — Risk-Aware Scheduling)"]
        AL["DentalClinic.AuditLog<br/>(Aland — Appointment Audit Log)"]
    end

    CORE["DentalClinic.Core<br/>(Shared IDs, Models, Contracts)"]
    DB[("DentalClinic.Data<br/>SQLite: clinic.db")]
    SUP["Supervisor<br/>(Review, QA & Release Approval)"]

    UI --> TC
    UI --> SC
    UI --> AL

    TC --> CORE
    SC --> CORE
    AL --> CORE

    TC --> DB
    SC --> DB
    AL --> DB

    SUP -. "Reviews PRs, Tests & Demos" .-> UI