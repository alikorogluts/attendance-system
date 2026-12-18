# Attendance System

[![API and mobile checks](https://github.com/alikorogluts/attendance-system/actions/workflows/build.yml/badge.svg)](https://github.com/alikorogluts/attendance-system/actions/workflows/build.yml)

University attendance management project with a Flutter mobile client, ASP.NET Core API and a separate MVC web application. Teachers manage courses and attendance records; students enroll with a course code and review their own attendance history.

## Project overview

| Module | Stack | Status |
| --- | --- | --- |
| [API](API/) | ASP.NET Core 10, EF Core, SQL Server | Included in this repository |
| [Mobile](yoklama_mobil/) | Flutter, Dart | Included in this repository |
| [MVC](MVC/) | ASP.NET Core MVC 9, Razor, EF Core | Separate legacy web application |
| Original archive API and mobile | ASP.NET Core 6, Flutter, Firebase | Original archive import pending |
| ForgetPasswordSite | ASP.NET Core MVC 6 | Independent original reset website; import pending |

The README describes the code currently on GitHub. The May 2025 archive contains a different API and mobile client; those sources and their independent reset website have not yet replaced the published implementation.

[API guide](API/README.md) · [Flutter setup](yoklama_mobil/README.md) · [Session checks](API/SessionChecks/Program.cs) · [MVC recovered web module](MVC/README.md)

| Role | Start here | What you can do |
| --- | --- | --- |
| Teacher | [Classroom tools](yoklama_mobil/lib/Screen/Teacher) | Create a course, share the code, manage the roster, correct attendance and filter reports |
| Student | [My courses](yoklama_mobil/lib/Screen/Student/StudentMainScreen.dart) | Join by code, compare absences with the limit and open a dated history |

## From registration to the first roster

```mermaid
sequenceDiagram
    participant App as Flutter
    participant API as ASP.NET Core
    participant Mail as University inbox
    participant DB as SQL Server
    App->>API: Request registration code
    API->>Mail: Send six digits over SMTP
    App->>API: Submit code and registration details
    API->>API: Verify and consume one-time code
    API->>DB: Save account with password hash
    App->>API: Sign in
    API-->>App: Issue an eight-hour session
    App->>API: Request roster with bearer token
    API->>DB: Filter by authenticated teacher
    API-->>App: Return matching students
```

## Architecture and source map

The recovered `MVC/` source is a separate legacy Razor web implementation with its own database; it is development-only, not a drop-in replacement for the API.

| Component | Responsibility |
| --- | --- |
| [Account controller](API/WebApplication1/Controllers/AcountController.cs) | Registration, login, session checks and logout |
| [Access store](API/WebApplication1/Services/AccessStore.cs) | Single-use codes, expiry, retry limits and session revocation |
| [Teacher controller](API/WebApplication1/Controllers/TeacherController.cs) | Class ownership, roster queries and attendance changes |
| [Student controller](API/WebApplication1/Controllers/StudentController.cs) | Enrollment and personal records scoped to the authenticated student |
| [Mobile client](yoklama_mobil/lib/Services/api.dart) | HTTPS requests and platform-backed token storage |

## Start locally

Install the .NET 10 SDK, EF Core 10 CLI, SQL Server and Flutter. The API and client must be upgraded together. The older client expects a verification code in the response and cannot authenticate against this version.

1. Set `ConnectionStrings__DefaultConnection` to a dedicated SQL Server development database. Review [migrations](API/WebApplication1/Migrations) before applying them.
2. For registration, set `SMTP_USER` and `SMTP_APP_PASSWORD` through the server environment. The mailer uses Gmail with STARTTLS. Never commit credentials.
3. Use a trusted HTTPS address reachable from the phone. See [Flutter setup](yoklama_mobil/README.md).

```sh
dotnet restore API/API.sln
dotnet ef database update --project API/WebApplication1/WepApi.csproj
dotnet run --project API/WebApplication1/WepApi.csproj --launch-profile WebApplication1
```

## Run the checks

These checks use a test mailbox and an in-memory database. They do not contact Gmail or a production database.

```sh
dotnet run --project API/PasswordChecks
dotnet run --project API/SessionChecks
cd yoklama_mobil
flutter pub get
flutter test
flutter analyze --no-fatal-infos --no-fatal-warnings
```

## Features in the current GitHub version

- Forgot-password flow: request a reset code (`POST /api/Acount/ForgetPassword`) and submit the emailed code with a new 10–128 character password (`POST /api/Acount/ResetPassword`). No Firebase or shared client API key is required.
- Teacher reports: filter lessons and individual sessions by name/date, inspect student records and explicitly copy only the filtered CSV to the clipboard. Handle exported student data as confidential.
- The old standalone reset website, PDF printing and Firebase push notifications are not enabled in this version; they need separate validated integration and, for FCM, fresh server-side credentials.

## Security and operational limits

- A verification code expires after five minutes or five incorrect attempts. Requests for a new code are limited to one per minute per address.
- Sessions and codes live in one API process. Restarting it signs users out. Multiple instances would need shared storage with atomic code consumption.
- Password recovery uses a separate single-use email code and revokes existing sessions after a successful reset. New passwords use ASP.NET Core Identity hashes. Successful legacy logins upgrade old records. Reset any remaining legacy passwords before using real student data.
- The API derives the student ID from the session. A course code grants enrollment only. Each history request also checks ownership.
