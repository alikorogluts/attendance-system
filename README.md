# Attendance System

A Flutter app and ASP.NET Core API for recording attendance by lesson. Teachers can create classes, review a roster, take attendance and correct earlier records.

## Follow a request

1. The [teacher screens](yoklama_mobil/lib/Screen/Teacher) display lessons and let a teacher select students.
2. The [mobile services](yoklama_mobil/lib/Services/TeacherServices) send attendance data to the [teacher controller](API/WebApplication1/Controllers/TeacherController.cs).
3. The [teacher service](API/WebApplication1/Services/TeacherServices.cs) handles the operation. The [data model](API/WebApplication1/Entities) separates enrollment from each attendance record.

## Local development

Use a development database and local configuration for authentication and email. Point the mobile services at an API address reachable from the emulator or device.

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
