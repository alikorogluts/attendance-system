# Attendance System · Flutter client

The [teacher screens](lib/Screen/Teacher) support class attendance and corrections. The [student screens](lib/Screen/Student) provide the student view.

## Local setup

Start the [ASP.NET Core API](../README.md) with synthetic data. Check the API addresses under [Services](lib/Services) and use a host reachable from the device. Run these commands from `yoklama_mobil`.

```sh
flutter doctor
flutter pub get
flutter analyze
flutter run
```

For a manual check, open a class with a test teacher account, mark one student present and reopen the attendance list. Correct the record and check that the updated state survives a refresh.
