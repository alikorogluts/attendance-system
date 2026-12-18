# Attendance System · Flutter

The [teacher screens](lib/Screen/Teacher) support roster management, attendance and corrections. The [student dashboard](lib/Screen/Student/StudentMainScreen.dart) displays enrolled courses, absences and attendance records.

## Application features

- Teacher: course creation, student lists, attendance and reports.
- Student: course enrollment, personal attendance history and absence limits.
- Account: email verification, sign-in, logout and password recovery.

This client matches the published API. The original archive's Firebase-enabled client is not included in the current version.

## Try the two roles

1. As a teacher, create a course and copy its six-character code.
2. As a student, select **Derse katıl**, enter the code and check **Derslerim**.
3. Record attendance as the teacher. Return to the student account, refresh and tap the course to see the date, period and status.

[API contract](../API/README.md) · [Student widget test](test/student_test.dart) · [Session transport](lib/Services/api.dart)

## Connect a phone

Start the [API](../README.md) first. Choose an HTTPS address that the device can reach and trust. The certificate must match the host. Set the origin without a trailing slash or an `/api` suffix.

```sh
flutter doctor
flutter pub get
flutter run --dart-define=API_BASE_URL=https://your-development-host.example:7170
```

The default origin is `https://10.0.2.2:7170` for the Android emulator. A physical phone needs a reachable hostname and a matching trusted certificate. The [HTTP client](lib/Services/api.dart) rejects other origins and disables redirects.

## Verify a session

Use test accounts. Register with the code delivered by email and sign in. Reopen the app, check that the teacher's classes load and sign out. Reopening should now show the login form. If the phone is offline during logout, the local credential is deleted and the server session expires separately.
