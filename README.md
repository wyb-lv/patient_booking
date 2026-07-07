# VMed — Doctor Appointment Booking System

VMed is a medical appointment booking web application built with **ASP.NET Core 8.0 MVC**. Patients can browse medical specialties, find a doctor, pick an available time slot, and book an appointment online. The system also provides dedicated areas for doctors to manage their schedules and appointments, and for administrators to manage doctors, patients, schedules, and bookings.

The UI is localized in **Vietnamese**.

## Tech Stack

- **Framework:** ASP.NET Core 8.0 (MVC + Razor Pages)
- **Language:** C# (.NET 8)
- **Database:** SQL Server
- **ORM:** Entity Framework Core 8 (code-first migrations)
- **Authentication:** ASP.NET Core Identity (`ApplicationUser`, roles)
- **Frontend:** Razor views, Bootstrap, jQuery

## Roles & Areas

The application is organized into three role-based areas:

### Patient (default area)
- Register and manage their own account
- Browse medical specialties and doctors
- Book an appointment through a guided flow:
  1. Choose a specialty
  2. Select a doctor
  3. Pick an available date and time slot
  4. Choose a service and confirm
- Receive a booking confirmation with a booking code
- View and edit their profile

### Doctor (`/DoctorArea`)
- View a dashboard of their appointments
- Manage their weekly schedule and time slots
- View patient details for their appointments
- Edit their doctor profile

### Admin (`/AdminArea`)
- Add, edit, delete, and search doctors
- Manage patients
- Manage doctor schedules
- View and manage all appointments

## Project Structure

```
Patient/
├── Areas/
│   ├── Admin/          # Admin area (controllers, views)
│   ├── Doctor/         # Doctor area (controllers, views)
│   └── Identity/       # ASP.NET Identity (ApplicationUser, auth pages)
├── Controllers/        # Patient-facing controllers (Home, Booking, Doctor, Specialty, Setting)
├── Models/             # Entities (Doctor, Patient, Appointment, Specialty, TimeSlot, Service…)
│   └── ViewModels/     # View models for the MVC views
├── Views/              # Razor views
├── Migrations/         # EF Core migrations
├── wwwroot/            # Static assets (css, js, lib)
├── Program.cs          # App startup & service configuration
└── appsettings.json    # Configuration & connection strings
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB, Express, or full) — accessible via the connection string
- Optional: `dotnet-ef` tool (`dotnet tool install --global dotnet-ef`)

### 1. Configure the database connection

Connection strings live in [Patient/appsettings.json](Patient/appsettings.json) under `ConnectionStrings`. Both `VMedContextConnection` and `MyDB` point at the same database. Update them to match your SQL Server instance:

```json
"ConnectionStrings": {
  "VMedContextConnection": "server=.;user Id=sa;password=YOUR_PASSWORD;database=VMedDB;TrustServerCertificate=true",
  "MyDB": "server=.;user Id=sa;password=YOUR_PASSWORD;database=VMedDB;TrustServerCertificate=true"
}
```

### 2. Apply migrations

From the `Patient` project folder, create/update the database:

```bash
cd Patient
dotnet ef database update
```

This creates the schema and applies the seed data (specialties, doctors, roles, and demo accounts).

### 3. Run the app

```bash
dotnet run
```

The app listens on the URLs defined in [Patient/Properties/launchSettings.json](Patient/Properties/launchSettings.json):

- HTTPS: `https://localhost:7149`
- HTTP: `http://localhost:5085`

## Seeded Accounts

The migrations seed an administrator and several doctor accounts, and demo patient accounts:

| Role   | Email                        |
| ------ | ---------------------------- |
| Admin  | `admin@gmail.com`            |
| Doctor | `dr.nguyenvanminh@vmed.com`  |
| Doctor | `dr.tranthihuong@vmed.com`   |
| Doctor | `dr.lequangdung@vmed.com`    |

Passwords are stored as pre-computed Identity hashes in the seed migrations, so the plaintext is not recorded here. You can register a new patient account through the app's **Register** page, or reset a seeded account's password via the Identity pages or by re-seeding with a known hash. Identity password requirements are relaxed in [Patient/Program.cs](Patient/Program.cs) (no uppercase/digit/non-alphanumeric required).

## Notes

- This repository is the **Patient area** of the VMed system; the Doctor and Admin areas are included as areas within the same project.
- `RequireConfirmedAccount` is enabled for sign-in — see [Patient/Program.cs](Patient/Program.cs) if you need to adjust account confirmation behavior during development.
