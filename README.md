# Smart Dental Clinic Management System with Interactive Odontogram, Risk-Aware Scheduling, and Compliance Auditing in C# 🦷💻

A C# / .NET management system, dashboard service, and console/UI architecture for **Dental Clinic Management System** (`DENTAL_CLINIC_MS`), designed to aggregate daily clinic operations, clinical charting, smart scheduling, staged billing, sterilization compliance, and role-based governance.

![Dental Clinic Management System Dashboard Preview](assets/dashboard-preview.png)

## 🎯 Target Completion & Supervision Timeline
- **Final Release & Defense:** March 2027
- **Team Size:** 3 Students + Project Supervisor
- **Primary Stack:** C# / .NET, Git & GitHub, Relational Database (SQL Server / SQLite), and UI/Service Layer (WPF, WinForms, .NET MAUI, ASP.NET Core MVC, or Blazor)

## 📋 Overview

The system separates core clinic domain logic, operational metrics, and clinical workflows from presentation code so your team can run services as a console utility or wire them into a desktop or web UI (such as WPF, WinForms, .NET MAUI, ASP.NET Core MVC, or Blazor).

### 🌟 Core Capabilities & Novel Contributions
- **Main Operations Dashboard 📊:** Tracks daily appointments, completed visits, active in-chair patients, waiting/checked-in patients, cancellations/no-shows, daily revenue, dental chair occupancy (`Chair 1` through `Chair N`), chronological queue ordering, and a `TimeProvider`-backed clock for deterministic testing.
- **Interactive Odontogram & Treatment Charting (Clinical Novelty) 🦷:** Provides an interactive tooth-by-tooth charting view where clicking a tooth updates clinical states (caries, crown, root canal, missing, implant), logs procedure dates, and links clinical notes to multi-visit treatment plans.
- **Smart Appointment Scheduler & No-Show Risk Analytics (Scheduling Novelty) 📅:** Combines a multi-chair weekly schedule grid with automated chair/dentist conflict alerts, no-show probability indicators (based on past cancellation history, lead time, and visit type), and an open-slot optimizer.
- **Treatment Plan Costing, Installments & Sterilization Audit (Workflow & Compliance Novelty) 🧾🩺:** Supports itemized procedure invoicing, staged treatment plan cost estimates with installment tracking, and autoclave/instrument sterilization cycle compliance logs.
- **Clinic Analytics, Role-Based Access & Audit Trail (Engineering Rigor) 🔐📈:** Delivers revenue vs. chair utilization insights, Role-Based Access Control (Admin, Dentist, Receptionist), and an activity audit log tracking sensitive access and changes.

## 🖥️ Screen & Module Previews

### 1. Main Operations Dashboard
![Dental Clinic Management System Main Dashboard](assets/dashboard-preview.png)
Displays daily appointment counts, chair occupancy, waiting patients, daily revenue, live dental chair status, active/upcoming queues, dentist availability, procedure breakdowns, and recent activity alerts.

### 2. Interactive Odontogram & Treatment Charting
![Interactive 3D Dental Odontogram and Treatment Charting](assets/f1.jpg)
Tracks patient clinical details and allergies alongside an interactive tooth map (caries, crown, root canal, missing, implant), quick charting actions, clinical treatment notes, a treatment planning checklist, and a historical/planned treatment timeline.

### 3. Smart Appointment Scheduler & No-Show Risk Analytics
![Smart Appointment Scheduler and No-Show Risk Analytics](assets/f2.jpg)
Features a multi-chair weekly schedule grid, automated chair conflict detection and resolution alerts, no-show risk scoring with outreach actions, and available slot optimization suggestions.

### 4. Digital Invoice, Treatment Plan Costing & Sterilization Audit
![Digital Invoice, Treatment Plan Costing and Sterilization Audit](assets/f3.jpg)
Combines itemized billing and installment tracking for multi-stage treatment plans with autoclave sterilization cycle logs (temperature, pressure, duration, indicator/audit status) and compliance checks.

### 5. Clinic Analytics, Role-Based Access & Audit Trail
![Clinic Analytics, Role-Based Access and Audit Trail](assets/f4.jpg)
Visualizes revenue against chair utilization rates, enforces role permissions across Admins, Dentists, and Receptionists, and records a timestamped system activity audit log.

# 🦷 Smart Dental Clinic Management System

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=csharp)
![Blazor](https://img.shields.io/badge/UI-Blazor%20Web%20App-512BD4?style=flat&logo=blazor)
![Database](https://img.shields.io/badge/Database-PostgreSQL%20%2F%20SQL%20Server-336791?style=flat&logo=postgresql)
![License](https://img.shields.io/badge/License-MIT-blue.svg)

A modern, clinical-grade Dental Clinic Management System built with **C# and .NET** using **Clean Architecture**. Designed to bridge clinical charting, patient safety, and regulatory accountability, it features an **Interactive SVG Odontogram**, a **Risk-Aware Scheduling Engine**, and **Tamper-Evident Compliance Auditing**.

---

## 📌 Table of Contents
- [Key Features](#-key-features)
- [Architecture & Project Structure](#-architecture--project-structure)
- [Tech Stack](#-tech-stack)
- [Core Domain Model](#-core-domain-model)
- [Getting Started](#-getting-started)
- [Running Tests](#-running-tests)
- [Roadmap](#-roadmap)
- [Security & Compliance Note](#-security--compliance-note)
- [Contributing](#-contributing)
- [License](#-license)

---

## ✨ Key Features

### 1. Interactive SVG Odontogram
* **Standard Dental Notation:** Supports **FDI World Dental Federation** and **Universal Numbering Systems** (Adult 1–32 / Primary A–T).
* **Surface-Level Charting:** Clickable SVG surfaces for every tooth (**Mesial, Distal, Occlusal/Incisal, Buccal/Facial, Lingual/Palatal**) plus root and periodontal status.
* **Color-Coded Clinical States:** Instant visual feedback for Caries, Fillings, Crowns, Implants, Root Canals, and Missing Teeth.
* **Versioned Chart History:** Time-stamped odontogram snapshots tied to each clinical visit for tracking patient progression.

### 2. Risk-Aware Scheduling Engine
* **Automated Risk Scoring:** Evaluates medical history flags (e.g., anticoagulants, uncontrolled diabetes, severe allergies, endocarditis risk, dental anxiety) to assign a dynamic `PatientRiskLevel`.
* **Smart Buffer Injection:** Automatically allocates extra chair time (+15–30 mins) for high-risk or anxious patients.
* **Clinical Guardrails:** Flags or blocks unsafe scheduling patterns (e.g., late-afternoon extractions for patients on blood thinners).
* **Pre-Appointment Checklists:** Triggers automated 24–48 hour clinical reminders (e.g., INR verification or prophylactic antibiotics).

### 3. Compliance Auditing & Security
* **Automated Change Tracking:** Uses an EF Core `SaveChangesInterceptor` to record `EntityName`, `RecordId`, `Action`, `BeforeJson`, `AfterJson`, `UserId`, `IPAddress`, and `TimestampUtc`.
* **Read-Access Logging:** Tracks who *viewed* sensitive patient records via ASP.NET Core middleware.
* **Tamper-Evident Audit Trail:** Append-only audit logs with SHA-256 hash chaining to detect unauthorized database modifications.
* **Role-Based Access Control (RBAC):** Granular permissions for `Admin`, `Dentist`, `Hygienist`, `Receptionist`, and `Auditor`.

---

## 🏗 Architecture & Project Structure

The solution follows **Clean Architecture** principles to decouple clinical business logic from infrastructure and UI frameworks.

```text
SmartDentalClinic/
├── src/
│   ├── SmartDental.Domain/           # Entities, Enums (FDI, Surfaces, RiskLevel), Domain Events
│   ├── SmartDental.Application/      # Use Cases, CQRS/Services, Risk Engine, Interfaces, DTOs
│   ├── SmartDental.Infrastructure/   # EF Core DbContext, AuditInterceptor, Identity, Hangfire Jobs
│   └── SmartDental.Web/              # Blazor Web App, Interactive SVG Odontogram, Compliance UI
├── tests/
│   ├── SmartDental.UnitTests/        # Risk Engine, Scheduling Rules, Domain Logic (xUnit + Moq)
│   └── SmartDental.IntegrationTests/ # Audit Trail, EF Core & API Tests (Testcontainers)
├── docs/                             # ERD diagrams, API specs, and clinical workflow notes
└── SmartDentalClinic.sln
