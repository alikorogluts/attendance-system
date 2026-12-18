# Attendance System — MVC Web Application

This is the later ASP.NET Core MVC source from the nested `source.rar → repos.rar` archive, including the active web project and three earlier companion projects. It is a distinct, legacy web implementation with Razor teacher and student screens, attendance management, batch editing/deletion, and Excel report generation. The Flutter client and API in the root repository are the independently maintained implementation; they do **not** share this MVC database schema.

## Features

- Teacher and student Razor interfaces.
- Lesson and attendance management, including batch changes.
- Excel report generation.

## Local setup (development only)

The source is preserved with its original .NET 9/EF Core 9 targets. The original solution builds the active web UI; the three companion projects are retained for historical reference and were also checked with individual Release builds. Live SQL Server, SMTP, browser flows and schema compatibility must be verified before any deployment. For that reason the entry point refuses to start outside Development. Use a separate SQL Server database; do not point this project at the mobile API database.

```sh
cd MVC
export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__DefaultConnection='<dedicated development SQL Server connection>'
export SMTP_USER='<test mailbox>'
export SMTP_APP_PASSWORD='<new application password>'
dotnet build AttendanceSystem.UI/AttendanceSystem.UI.csproj -c Release
dotnet ef database update --project AttendanceSystem.UI
dotnet run --project AttendanceSystem.UI --urls https://localhost:7240
```

Obsolete connection strings and SMTP credentials were excluded. Rotate any credentials formerly stored in the archives. New registration passwords are hashed; existing legacy plaintext accounts are intentionally not accepted. Migrate or reset them separately. Authenticated record queries were scoped to the owner, cookie settings tightened, account actions rate limited, and form/AJAX anti-forgery checks added. The code requires additional testing, dependency audit and schema reconciliation before production. Treat student records and exported reports as confidential.

The checked-in front-end library subset retains the files actually referenced by the Razor views and their licenses. Build outputs, private data, certificates and machine-specific configuration are excluded.
