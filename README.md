# KeelteKooli — Language School Management System

**KeelteKooli** (*Keelekool*) is an ASP.NET MVC 5 web application for managing a language school's courses, teachers, and student enrollments. It provides role-based workflows for **Guests**, **Students**, **Teachers**, and **Administrators**, backed by Entity Framework 6 and SQL Server LocalDB.

> **Note:** The application user interface and domain labels are in **Estonian** (e.g., *Kursused*, *Minu kursused*, *Õpetajad*, *Registreeringud*).

---

## Table of Contents

- [Features & User Roles](#features--user-roles)
- [Screenshots](#screenshots)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Data Model & Registration Workflow](#data-model--registration-workflow)
- [Getting Started](#getting-started)
- [Seeded Accounts & Sample Data](#seeded-accounts--sample-data)

---

## Features & User Roles

### Guest (Unauthenticated)
- View the landing page (`/`) and about page (`/Home/About`).
- Browse the public course catalog (`/Trainings`) showing language, CEFR level (`A1`–`C2`), instructor name, price (`€`), and remaining seat count (`Vabu kohti`).
- Register a new account (`/Account/Register`) — newly registered users are automatically assigned the **`Student`** role.

### Student (`Student` role)
- Browse available courses at `/Trainings` (courses the student has already registered for—unless cancelled—are automatically filtered out of the catalog).
- Enroll in any course with open seats via **Registreeru kohe**, creating a registration with `Ootel` (*Pending*) status.
- View personal enrollments and approval status under **Minu kursused** (`/Trainings/MyCourses`), including start/end dates, price, teacher, and whether the registration is awaiting admin confirmation or approved.

### Teacher (`Teacher` role)
- Access the **Õpetajad** dashboard (`/Teacher/Dashboard`) to view teacher profiles.

### Administrator (`Admin` role)
- **Course Management (`/Trainings`):** Create new courses/trainings (`/Trainings/Create`), edit existing details (`/Trainings/Edit/{id}`), or delete trainings (`/Trainings/Delete/{id}`).
- **Teacher Management (`/Teacher/Dashboard`):** View all teacher profiles, create new teacher profiles with custom avatar image upload (`/Teacher/CreateProfile`, stored in `Images/Teachers/`), and delete profiles.
- **Registration Approval (`/Registrations`):** Review pending student enrollment requests (*Ootel registreerimised*), approve (**Kinnita**) or cancel (**Tühista**) them, and view processed registration history (*Kinnitatud ja tühistatud*).

---

## Screenshots

### Home & Authentication

| Home Page (`/`) | Login Page (`/Account/Login`) |
| :---: | :---: |
| ![Home Page](docs/screenshots/home.png) | ![Login Page](docs/screenshots/login.png) |

### Course Catalog (Guest vs. Student)

| Guest Catalog (`/Trainings`) | Student Catalog (`/Trainings`) |
| :---: | :---: |
| ![Guest Course Catalog](docs/screenshots/courses-guest.png) | ![Student Course Catalog](docs/screenshots/courses-student.png) |

### Student Dashboard

| My Courses / Learning Plan (`/Trainings/MyCourses`) |
| :---: |
| ![My Courses](docs/screenshots/my-courses.png) |

### Administrator Views

| Admin Course Catalog (`/Trainings`) | Create New Course (`/Trainings/Create`) |
| :---: | :---: |
| ![Admin Course Catalog](docs/screenshots/courses-admin.png) | ![Create Course](docs/screenshots/create-course.png) |

| Teacher Profiles Dashboard (`/Teacher/Dashboard`) | Registration Management (`/Registrations`) |
| :---: | :---: |
| ![Teacher Profiles Dashboard](docs/screenshots/teachers-dashboard.png) | ![Registration Management](docs/screenshots/registrations-admin.png) |

---

## Tech Stack

- **Framework:** ASP.NET MVC 5 (`5.2.9`) on **.NET Framework 4.7.2**
- **ORM & Migrations:** Entity Framework 6 (`6.5.1`, Code First)
- **Authentication & Authorization:** ASP.NET Identity (`2.2.4`) with OWIN Cookie Authentication (`Microsoft.Owin 4.2.2`)
- **Database:** SQL Server Express LocalDB (`(LocalDb)\MSSQLLocalDB`) with attached `.mdf` database in `App_Data/`
- **Frontend:** Razor Views (`.cshtml`), Bootstrap `5.2.3`, Bootstrap Icons `1.11.1`, jQuery `3.7.0`, Inter font

---

## Project Structure

```text
KeelteKooli-master/
├── KeelteKooli.slnx                   # Visual Studio solution file
├── docs/
│   └── screenshots/                   # UI screenshots used in this README
├── KeelteKooli/                       # Main ASP.NET MVC 5 web application
│   ├── App_Data/                      # LocalDB database files (.mdf / .ldf)
│   ├── App_Start/                     # Route, Bundle, Filter, Identity & OWIN Auth config
│   ├── Controllers/
│   │   ├── AccountController.cs       # Login, Register (assigns Student role), LogOff
│   │   ├── HomeController.cs          # Landing, About, and Contact pages
│   │   ├── ManageController.cs        # Account & password management
│   │   ├── RegistrationsController.cs # Admin approval / cancellation of enrollments
│   │   ├── TeacherController.cs       # Teacher dashboard, profile creation & photo upload
│   │   └── TrainingsController.cs     # Course catalog, enrollment, MyCourses, CRUD
│   ├── Images/Teachers/               # Uploaded teacher profile photos
│   ├── Migrations/
│   │   ├── Configuration.cs           # EF6 migrations config & initial data seeder
│   │   └── *.cs                       # Code-First migration history
│   ├── Models/
│   │   ├── Course.cs                  # Course entity (Nimetus, Keel, Tase, Kirjeldus)
│   │   ├── Teacher.cs                 # Teacher entity (Nimi, Kvalifikatsioon, FotoPath)
│   │   ├── Training.cs                # Scheduled course offering (dates, price, capacity)
│   │   ├── Registration.cs            # Enrollment + RegistrationStatus enum
│   │   └── IdentityModels.cs          # ApplicationUser & ApplicationDbContext
│   ├── Views/                         # Razor views grouped by controller
│   └── Web.config                     # Connection strings & runtime bindings
└── TARpv25KeelteKool.XUnitTesting/    # Separate xUnit stub project (template placeholder)
```

---

## Data Model & Registration Workflow

| Entity | Key Fields | Purpose |
| :--- | :--- | :--- |
| **`Course`** | `Id`, `Nimetus`, `Keel`, `Tase`, `Kirjeldus` | Language course definition (name, language, CEFR level). |
| **`Teacher`** | `Id`, `Nimi`, `Kvalifikatsioon`, `FotoPath`, `ApplicationUserId` | Instructor profile optionally linked to an `ApplicationUser`. |
| **`Training`** | `Id`, `CourseId`, `TeacherId`, `CourseName`, `CourseKeel`, `CourseTase`, `AlgusKuupaev`, `LoppKuupaev`, `Hind`, `MaxOsalejaid` | Concrete scheduled course run with start/end dates, price, and max participants. |
| **`Registration`** | `Id`, `TrainingId`, `ApplicationUserId`, `Staatus` | Links a student user to a training with a status enum. |

**Registration Status (`RegistrationStatus`) lifecycle:**
1. **`Ootel` (`0` — Pending):** Created automatically when a student clicks **Registreeru kohe**. Shown with a yellow badge in **Minu kursused** and listed in **Ootel registreerimised** for admins.
2. **`Kinnitatud` (`1` — Confirmed):** Set when an admin clicks **Kinnita** on `/Registrations`. Counts toward occupied seats (`kinnitatudCount / MaxOsalejaid`) in the catalog.
3. **`Tuhistatud` (`2` — Cancelled):** Set when an admin clicks **Tühista** on `/Registrations`. Frees the student to re-register for that training if needed.

---

## Getting Started

### Prerequisites

- **Windows**
- **Visual Studio 2022+** (or MSBuild + .NET Framework 4.7.2 Developer Pack) with the **ASP.NET and web development** workload
- **SQL Server Express LocalDB** (`MSSQLLocalDB`)
- **IIS Express** (included with Visual Studio)

### Option 1: Run from Visual Studio

1. Open `KeelteKooli.slnx` in Visual Studio.
2. Restore NuGet packages if prompted (`packages/` is already included in this repository).
3. Verify the `DefaultConnection` string in `KeelteKooli/Web.config`:
   ```xml
   <add name="DefaultConnection"
        connectionString="Data Source=(LocalDb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\aspnet-KeelteKooli-20260120042137.mdf;Initial Catalog=aspnet-KeelteKooli-20260120042137;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```
4. *(Optional, to re-run seeding)* Open **Package Manager Console** (`Tools -> NuGet Package Manager -> Package Manager Console`) and run:
   ```powershell
   Update-Database
   ```
5. Press **F5** (or **Ctrl+F5**) to build and launch the site in IIS Express.

### Option 2: Build & Run from the Command Line

1. Ensure LocalDB is running:
   ```powershell
   sqllocaldb start MSSQLLocalDB
   ```
2. Build the web project with MSBuild:
   ```powershell
   MSBuild.exe KeelteKooli\KeelteKooli.csproj /p:Configuration=Debug
   ```
3. *(Optional)* Run EF6 database seed/update using the bundled `ef6.exe` tool:
   ```powershell
   .\packages\EntityFramework.6.5.1\tools\net45\any\ef6.exe database update `
     --assembly KeelteKooli\bin\KeelteKooli.dll `
     --connection-string "Data Source=(LocalDb)\MSSQLLocalDB;AttachDbFilename=$PWD\KeelteKooli\App_Data\aspnet-KeelteKooli-20260120042137.mdf;Initial Catalog=aspnet-KeelteKooli-20260120042137;Integrated Security=True" `
     --connection-provider System.Data.SqlClient
   ```
4. Start IIS Express pointing at the `KeelteKooli` folder:
   ```powershell
   & "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\KeelteKooli" /port:54321
   ```
5. Open `http://localhost:54321/` in your browser.

---

## Seeded Accounts & Sample Data

`KeelteKooli/Migrations/Configuration.cs` automatically seeds roles (`Admin`, `Teacher`, `Student`), demo accounts, teachers, and 6 language courses.

### Demo Accounts (Password for all: `Test123!`)

| Role | Email | Password | Capabilities |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@test.ee` | `Test123!` | Full course CRUD, teacher profile management, registration approval/cancellation |
| **Student** | `student@test.ee` | `Test123!` | Enroll in courses, track registration status in *Minu kursused* |
| **Teacher** | `smith@test.ee` | `Test123!` | View teacher profiles dashboard |
| **Teacher** | `johnson@test.ee` | `Test123!` | View teacher profiles dashboard |
| **Teacher** | `brown@test.ee` | `Test123!` | View teacher profiles dashboard |
| **Teacher** | `davis@test.ee` | `Test123!` | View teacher profiles dashboard |
| **Teacher** | `wilson@test.ee` | `Test123!` | View teacher profiles dashboard |
| **Teacher** | `miller@test.ee` | `Test123!` | View teacher profiles dashboard |

### Seeded Courses

| Course Name | Language | Level | Teacher | Price | Max Seats |
| :--- | :--- | :--- | :--- | ---: | ---: |
| English for Beginners | Inglise | A1 | John Smith | 150 € | 12 |
| Business English | Inglise | C1 | Emily Johnson | 250 € | 12 |
| German Intermediate | Saksa | B1 | Michael Brown | 180 € | 12 |
| French Basics | Prantsuse | A2 | Sarah Davis | 160 € | 12 |
| Spanish Conversation | Hispaania | B2 | Robert Wilson | 200 € | 12 |
| Estonian for Foreigners | Eesti | A1 | Jennifer Miller | 120 € | 12 |
