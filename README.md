# Attendance System

An academic attendance tracking system for teachers and students. The original API, Flutter application and independent password reset website are restored from the May 2025 project backup. The earlier MVC web module is also retained as a separate application.

## Interface screenshots

Real captures of the restored ASP.NET Core MVC module running in an isolated development environment. No real student records or credentials are shown. These are the historical web screens, not screenshots of the Flutter app.

| MVC sign in | MVC registration |
| --- | --- |
| [![Attendance sign in](docs/screenshots/mvc-login.jpg)](docs/screenshots/mvc-login.jpg) | [![Attendance registration](docs/screenshots/mvc-register.jpg)](docs/screenshots/mvc-register.jpg) |

**Independent password reset website**

Actual original Razor form rendered in a local .NET 10 compatibility test with a synthetic reset-code verification response. No real account was used and no password change was submitted. The repository still targets the original .NET 6 framework.

[![Password reset form](docs/screenshots/password-reset.jpg)](docs/screenshots/password-reset.jpg)

## Project structure

| Component | Technology | Purpose |
|---|---|---|
| [API](API/) | ASP.NET Core 6, EF Core, SQL Server | Teacher and student accounts, lessons, enrollment, attendance records, Firebase notifications and password reset |
| [Mobile app](yoklama_mobil/) | Flutter, Firebase Cloud Messaging | Teacher and student workflows, attendance and reports |
| [ForgetPasswordSite](ForgetPasswordSite/) | ASP.NET Core MVC 6 | Verify emailed reset links and set a new password through the original API |
| [MVC](MVC/) | ASP.NET Core MVC 9, EF Core | Earlier standalone web application; separate database model |

## Local setup

Use a disposable SQL Server database and a test SMTP mailbox. The API and password reset site target .NET 6 as in the original project; the MVC module targets .NET 9. Install the corresponding SDKs and trusted development HTTPS certificates.

### API

Deployment configuration files are intentionally not included. Supply settings via local environment variables (never commit real values):

- ConnectionStrings__DefaultConnection: local SQL Server connection string.
- ApiKey: a new development API key; use the same value in the password reset website and mobile app.
- Email__SmtpServer, Email__SmtpPort, Email__SenderEmail, Email__SenderName, Email__SmtpPassword: test SMTP configuration. Set SMTP port explicitly.
- FireBase__type, FireBase__project_id, FireBase__private_key_id, FireBase__private_key, FireBase__client_email, FireBase__client_id, FireBase__auth_uri, FireBase__token_uri, FireBase__auth_provider_x509_cert_url, FireBase__client_x509_cert_url and FireBase__universe_domain: supply the corresponding fields from your own service account configuration locally.

From the repository root:

    dotnet build API/API.sln
    dotnet ef database update --project API/WebApplication1/WepApi.csproj
    dotnet run --project API/WebApplication1/WepApi.csproj --urls https://localhost:7223

The existing migration history and API routes are unchanged. The original password recovery workflow reads the reset website URL from the database: insert a development row into the ForgetPasswordSite table with Url set to https://localhost:7018/Home/Index/ (including the trailing slash). The API appends the generated code to this URL.

### Password reset website

Set ApiSettings__ApiKey to the same development key and ApiSettings__BaseUrl to https://localhost:7223. Run:

    dotnet build ForgetPasswordSite/ForgetPasswordSite.sln
    dotnet run --project ForgetPasswordSite/ForgetPasswordSite/ForgetPasswordSite.csproj --urls https://localhost:7018

Request a reset email from the mobile app. The website calls the API's original verify-reset-code and reset-password endpoints. In a test environment, open the link from the mailbox and choose a new password.

### Mobile app

Install Flutter with Dart 3.7 or compatible. Configure your own Firebase project with FlutterFire CLI; provide its generated firebase_options.dart and native Google configuration files locally. Alternatively, use the environment-backed Firebase options in the repository with FIREBASE_ANDROID_* or FIREBASE_IOS_* Dart defines. Native Firebase configuration files are not committed. Generate any omitted platform tool-cache files with Flutter.

    cd yoklama_mobil
    flutter pub get
    flutter run --dart-define=ATTENDANCE_API_URL=https://YOUR_DEV_HOST:7223 --dart-define=ATTENDANCE_API_KEY=YOUR_DEV_KEY

Use an API address reachable by your emulator or device. Dart defines are compiled into the mobile client, so they are not a production authentication security boundary.

### MVC web module

See [MVC/README.md](MVC/README.md). The MVC web module has a separate schema and is not the mobile API.

## Security and scope

This is the original academic project, not a production-ready application. The original login, lesson, attendance, notification and reset business logic is retained. The release removes hardcoded default password literals and embedded SQL, SMTP, Firebase and shared API credentials; secret configuration is supplied at runtime. This source snapshot is for historical study only and is not a secured deployment. The owner has deferred changes to the original account-password and reset behavior. The original version still uses a shared API key, plaintext account passwords, permissive CORS, certificate-validation overrides in the mobile client and a legacy password-reset request format. Do not deploy with real student data or expose the API publicly without addressing these issues. .NET 6 is no longer supported; upgrading the runtime and security model is a separate task. Rotate all previously committed credentials. Build verification does not establish real database, email or mobile-device functionality. The archive’s legacy project name and public routes were preserved to maintain compatibility.
