<p align="center">
  <img src="docs/banner.svg" alt="Clinic Appointments — bookings, schedules and staff roles in one API" width="100%">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-0B1A33" alt="ASP.NET Core Web API">
  <img src="https://img.shields.io/badge/EF%20Core-SQLite-2E9E8F" alt="EF Core with SQLite">
  <img src="https://img.shields.io/badge/auth-JWT%20%2B%20roles-4A7FD0" alt="JWT and roles">
</p>

A REST API for a small clinic: staff sign in with their role, the front office books and updates appointments, doctors see the schedule, and an administrator manages staff accounts.

Built with **ASP.NET Core Web API (.NET 10)**.

---

## Features

- **Appointments**: list, view, book and update, with filtering and pagination
- **Doctors**: each appointment belongs to a doctor, and a doctor's account is linked to its doctor record
- **Staff accounts**: sign-in with JWT, create and delete accounts (admin only)
- **Role-based access**: three roles, each allowed only what it needs
- **Profile photos**: upload, view and remove a staff photo, with a shared default image
- **Validation**: bad input is rejected with clear `400` messages before it reaches the database
- **Interactive docs**: every endpoint can be tried from the Scalar page

## Tech stack

| Area | Used |
|---|---|
| Framework | ASP.NET Core Web API, .NET 10 |
| Database | SQLite with Entity Framework Core and migrations |
| Auth | ASP.NET Core Identity, JWT Bearer tokens |
| API docs | OpenAPI and Scalar |
| Images | SkiaSharp (checks that an upload is a real JPEG or PNG) |

## Project structure

```
ClinicApp/
├── Controllers/   HTTP endpoints only: read the request, return the response
├── Services/      The work itself: queries, rules, saving
├── DTOs/          The shapes that go in and out of the API
├── Models/        Database entities and the EF Core context
├── Helpers/       Roles, statuses, options classes, custom validation, admin seeding
├── Migrations/    Database schema history
└── Assets/        Default profile photo
```

## Roles and permissions

| Endpoint | Anyone | Doctor | Front office | Admin |
|---|:-:|:-:|:-:|:-:|
| `POST /api/accounts/login` | ✅ | ✅ | ✅ | ✅ |
| `GET /api/appointments` |  | ✅ | ✅ | ✅ |
| `GET /api/appointments/{id}` |  | ✅ | ✅ | ✅ |
| `POST /api/appointments` |  |  | ✅ | ✅ |
| `PATCH /api/appointments/{id}` |  |  | ✅ | ✅ |
| `POST /api/accounts/create` |  |  |  | ✅ |
| `DELETE /api/accounts/{id}` |  |  |  | ✅ |
| `GET / PUT / DELETE /api/accounts/{id}/photo` |  | own photo | own photo | ✅ |

Requests without a token get `401 Unauthorized`; requests from a role that isn't allowed get `403 Forbidden`.

## Listing appointments

`GET /api/appointments` accepts optional query parameters:

| Parameter | Example | Meaning |
|---|---|---|
| `doctorId` | `102` | Only this doctor's appointments |
| `patientId` | `1111` | Only this patient's appointments |
| `status` | `Scheduled` | `Scheduled`, `Completed`, `Cancelled` or `NoShow` |
| `scheduledFrom` / `scheduledTo` | `2026-12-20` | Date range |
| `page` / `pageSize` | `1` / `5` | Pagination (defaults: page 1, 5 per page) |

The response holds the page of appointments (`data`) and the paging details (`query`): total rows, total pages, and whether there is a next or previous page.

## Validation rules

- An appointment can't be in the past, or more than `MaxAdvanceDays` ahead (3 days, set in `appsettings.json`)
- `doctorId` must be 100 or more, and `patientId` must be 1000 or more
- In the database, every appointment must point to an existing doctor (foreign key), and a doctor can't be deleted while they have appointments
- A status must be one of the four allowed values
- A new account needs a valid email, matching password and confirmation, and a valid role
- A `DOCTOR` account must be linked to a `doctorId`; other roles must not have one
- A photo must be a real JPEG or PNG, up to 2 MB

## Getting started

**Requirements:** .NET 10 SDK and the EF Core tool (`dotnet tool install --global dotnet-ef`).

1. Set the local secrets (kept outside the project, never committed):

   ```
   dotnet user-secrets set "SeedAdmin:Email" "admin@clinic.com"
   dotnet user-secrets set "SeedAdmin:Password" "Admin@1234"
   dotnet user-secrets set "Jwt:SigningKey" "<any random string of 32+ characters>"
   ```

2. Create the database:

   ```
   dotnet ef database update
   ```

3. Run the API:

   ```
   dotnet run
   ```

   On first run, an admin account is created from the secrets above. Three doctors (101, 102, 103) are added by the migrations.

4. Try it:
   - Open `http://localhost:5123/scalar` for the interactive docs, or
   - Open `ClinicApp.http` in VS Code (REST Client extension) and send the requests from top to bottom. The login requests save their tokens, so the requests below them work without copying anything.

> The admin email and password above are local demo values for trying the project. Use your own in any real setup.

## What I learned

- Designing a REST API: resources, HTTP methods and status codes
- Splitting an app into controllers, services, DTOs and models
- Validating input with data annotations and writing custom validation attributes
- Reading settings with the options pattern, and keeping secrets in User Secrets
- Modelling relationships, constraints, indexes and seed data with EF Core, and evolving the schema with migrations
- Filtering and paginating queries
- Authentication with ASP.NET Core Identity and JWT, and authorization by role
- Handling file uploads safely

## Acknowledgements

Built during the ASP.NET Core Web API program at Tuwaiq Academy (December 2026), based on the
program's [reference project](https://github.com/OmarInCS/tuwaiq-asp-api-20261206).

## See also

**[Raqeeb](https://github.com/HoorAlrasheed/raqeeb)** — my independent follow-up project: an AI usage
governance API with risk-based approvals, a metered gateway, automatic suspension, an append-only
audit trail and 72 integration tests.

## Author

**Hoor Yaser Alrasheed** · [GitHub](https://github.com/HoorAlrasheed) · [LinkedIn](https://www.linkedin.com/in/hoor-alrasheed-676b27331)
