# Attendance API

ASP.NET Core 10 · Entity Framework Core · SQL Server

This guide covers the currently published API. The original archive API targets .NET 6 and uses different routes and credentials; its import is pending.

[Project setup](../README.md#start-locally) · [Flutter client](../yoklama_mobil/README.md) · [Integration checks](SessionChecks/Program.cs)

## Session lifecycle

The API retains the original `Acount` spelling for Flutter compatibility. Request an email code with `POST /api/Acount/SendCode`, then register via `POST /api/Acount/Register`. A successful `POST /api/Acount/Login` returns a session token. Send it as `Authorization: Bearer <session>` over HTTPS. Logout revokes the session.

## Classroom workflow

| Method | Route | Access |
| --- | --- | --- |
| POST | `/api/Teacher/CreateLesson` | Teacher creates a class and receives a course code |
| POST | `/api/Student/RegisterLesson` | Student joins with a JSON body such as `{"uniqueCode":"DEMO23"}` |
| GET | `/api/Student/GetMyLesson` | Student lists personal enrollments and absence limits |
| POST | `/api/Teacher/SaveAttendance` | Teacher records attendance for their own class |
| GET | `/api/Student/GetStudentMyLessonDetails?studentLessonId=7` | Student reads a single enrollment history |
| PUT | `/api/Teacher/UpdateAttendance` | Teacher corrects an existing entry |

Use the enrollment ID returned by the API. Duplicate enrollment returns 409. Unknown codes and inaccessible enrollment records return 404. A valid enrollment with no attendance yet returns an empty array.

## Local configuration and verification

Provide `ConnectionStrings__DefaultConnection`, `SMTP_USER` and `SMTP_APP_PASSWORD` through the server environment. Keep mail and database credentials out of the mobile build. Run the session checks against the isolated test store before changing role or ownership rules.
