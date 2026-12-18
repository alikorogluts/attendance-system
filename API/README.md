# Attendance System — Original API

ASP.NET Core 6 · Entity Framework Core · SQL Server · Firebase Cloud Messaging

The original May 2025 API implements teacher and student accounts, course enrollment, attendance, reports, email verification, notification delivery and reset links. It is the API used by the archived Flutter client and independent password reset site.

See [local setup](../README.md#local-setup) and [ForgetPasswordSite](../ForgetPasswordSite/README.md). Supply all local configuration outside Git; no deployment credentials or default password are included.

**Historical source only.** Existing business logic, including the legacy password flow, is intentionally preserved. The original shared-key authentication, plaintext password handling and reset behavior are not suitable for real student data, production or public deployment. Upgrade them before deploying. The original API's local build could not be completed because two required NuGet packages were not available offline; this is not a verified production build.
