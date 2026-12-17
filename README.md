# Attendance System

A Flutter app and ASP.NET Core API for recording attendance by lesson. Teachers can create classes, review a roster, take attendance and correct earlier records.

## Follow a request

1. The [teacher screens](yoklama_mobil/lib/Screen/Teacher) display lessons and let a teacher select students.
2. The [mobile services](yoklama_mobil/lib/Services/TeacherServices) send attendance data to the [teacher controller](API/WebApplication1/Controllers/TeacherController.cs).
3. The [teacher service](API/WebApplication1/Services/TeacherServices.cs) handles the operation. The [data model](API/WebApplication1/Entities) separates enrollment from each attendance record.

## Local development

The API targets .NET 6 and uses SQL Server. Check the connection in [ApplicationDbContext](API/WebApplication1/Context/ApplicationDbContext.cs) before running. Use a separate test database and review [the login service](API/WebApplication1/Services/LoginServices.cs) before creating accounts. New accounts use ASP.NET Core Identity password hashes. A successful legacy login replaces the old value in the existing password column. Reset remaining legacy credentials before production use. The prototype still lacks server-side session enforcement and registration code verification. Use synthetic credentials only.

For outgoing verification mail, set `SMTP_USER` and `SMTP_APP_PASSWORD` on the server. Use a fresh app password for a dedicated test mailbox. Missing settings disable sending.

Install the Flutter SDK and run `flutter doctor`. Point the mobile services at an API address reachable from the emulator or device. A physical phone resolves localhost to itself.

Run the backend from the repository root.

```sh
dotnet restore API/API.sln
dotnet run --project API/WebApplication1/WepApi.csproj
```

Start the Flutter client in a second terminal.

```sh
cd yoklama_mobil
flutter pub get
flutter run
```

The [migrations](API/WebApplication1/Migrations) describe the database schema. Use synthetic students and classes for local testing.
