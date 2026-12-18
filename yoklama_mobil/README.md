# Attendance System · Flutter

The [teacher screens](lib/Screen/Teacher) support roster management, attendance and corrections. Students have a [landing page](lib/Screen/Student) and logout.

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
