<p align="center">
  <img src="FrontEnd/public/assets/logo.png" alt="Madarik Logo" width="160" />
</p>

<h1 align="center">Madarik — Library Management System</h1>

<p align="center">
  A full-stack Library Management System built with <strong>ASP.NET Core 8</strong>, <strong>Oracle Database (Dapper &amp; Entity Framework Core)</strong>, and <strong>Angular 21</strong>.
</p>

---

## Overview

Madarik is a bilingual-ready (RTL Arabic interface) library management platform designed to manage books, authors, publishers, categories, members, user accounts, borrowing rules, and borrowing transactions. It provides a public catalog, a member self-service portal, and a role-protected administrative dashboard.

---

## Architecture

The repository is organized as a multi-project .NET solution alongside an Angular SPA frontend:

```text
LibraryProject/
├── LibraryProject.Core/      # Domain models, DTOs, DbContext, repository & service interfaces
├── LibraryProject.Infra/     # Dapper / Oracle stored-procedure repositories and business services
├── LibraryProject.API/       # ASP.NET Core 8 Web API, JWT auth, Swagger, middleware, static covers
├── FrontEnd/                 # Angular 21 single-page application (Madarik)
└── LibraryProject.sln        # Visual Studio solution file
```

---

## Tech Stack

### Backend
- **Framework:** ASP.NET Core 8 (`net8.0`)
- **Database:** Oracle Database (`Oracle.ManagedDataAccess.Core` & `Oracle.EntityFrameworkCore`)
- **Data Access:** Dapper (with `OracleDynamicParameters` for `REF CURSOR` stored procedures) and Entity Framework Core
- **Authentication & Security:** JWT Bearer authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`), BCrypt password hashing (`BCrypt.Net-Next`)
- **API Documentation:** Swagger / OpenAPI (`Swashbuckle.AspNetCore`)

### Frontend
- **Framework:** Angular 21 (`@angular/core`, `@angular/router`, `@angular/forms`)
- **Language:** TypeScript 5.9
- **Icons & Styling:** Bootstrap Icons, custom RTL-first CSS
- **Testing:** Vitest & jsdom

---

## Key Features

- **Public Catalog:** Browse available books, view book details, and register or sign in.
- **Role-Based Access Control:** Route guards and JWT role protection separating Public, Member (`/portal`), and Admin (`/admin`) workflows.
- **Admin Dashboard:** Summary metrics and management views for all library entities (`Dashboard`, `Books`, `Authors`, `Publishers`, `Categories`, `Members`, `Borrowings`, `BorrowingRules`, `Users`).
- **Member Portal:** Members can browse the catalog, inspect book availability, and track their borrowing history (`/portal/my-borrowings`).
- **Media Storage:** Static book cover uploads stored under `LibraryProject.API/wwwroot/images/covers/`.
- **Unified API Responses:** Standardized `ApiResponse` envelope and global exception handling middleware (`GlobalExceptionMiddleware`).

---

## API Controllers

| Controller | Purpose |
| --- | --- |
| `AuthController` | User login, registration, and JWT token issuance |
| `BooksController` | Book catalog CRUD and cover management |
| `AuthorsController` | Author management |
| `PublishersController` | Publisher management |
| `CategoriesController` | Book category management |
| `MembersController` | Library member records |
| `BorrowingsController` | Issue, return, and track book borrowings |
| `BorrowingRulesController` | Borrowing limits, durations, and policy rules |
| `DashboardController` | Administrative statistics and overview data |
| `LoginsController` | User account credentials and login administration |
| `RolesController` | Role lookup and assignment |

---

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (with npm)
- Oracle Database instance (configured by default for `localhost:1521/XEPDB1`)

### 1. Backend Setup (`LibraryProject.API`)

1. Update the database connection string and JWT settings in `LibraryProject.API/appsettings.json` as needed:
   ```json
   "ConnectionStrings": {
     "DBConnectionString": "Data Source=localhost:1521/XEPDB1;User Id=Library_Project;Password=YOUR_PASSWORD;"
   }
   ```
2. Restore dependencies and run the API:
   ```bash
   dotnet restore
   dotnet run --project LibraryProject.API
   ```
3. By default (`launchSettings.json`), the API listens on `http://localhost:5055` (and `http://localhost:7000`), with Swagger UI available at `/swagger`.

### 2. Frontend Setup (`FrontEnd`)

1. Install dependencies:
   ```bash
   cd FrontEnd
   npm install
   ```
2. Verify the API base URL in `FrontEnd/src/environments/environment.development.ts`:
   ```ts
   export const environment = {
     production: false,
     apiUrl: 'http://localhost:5055/api'
   };
   ```
3. Start the Angular development server:
   ```bash
   npm start
   ```
4. Open `http://localhost:4200` in your browser.
