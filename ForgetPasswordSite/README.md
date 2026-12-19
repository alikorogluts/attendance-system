# Attendance System — Password Reset Website

The original ASP.NET Core MVC 6 website is a companion to the archived Attendance System API. It opens emailed reset links, verifies the code with the API and submits the user's new password through the original reset workflow.

## Interface screenshot

[![Original reset form](../docs/screenshots/password-reset.jpg)](../docs/screenshots/password-reset.jpg)

The screenshot is from a local compatibility preview with a synthetic verification response. It does not validate the live password reset workflow.

## Local development

Use an isolated test database and local HTTPS; do not use actual student accounts. Set the site API address and development API key using local environment variables, as described in the [main README](../README.md#password-reset-website). Start the API first, then build and start the website.

    dotnet build ForgetPasswordSite.sln
    dotnet run --project ForgetPasswordSite/ForgetPasswordSite.csproj --urls https://localhost:7018

The original layout and controllers are retained. Deployment configuration files are excluded. The original legacy password protocol requires a later security upgrade and must not be publicly deployed with real accounts.
