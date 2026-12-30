# Employees Attendance API

ASP.NET Core 9 Web API for employee attendance, built as a training project and kept as a reference for the stack I work in.

## What is in it

- Employees, departments and attendance records over EF Core and SQL Server
- Registration and login, with passwords hashed by BCrypt
- JWT bearer authentication and role-based authorization
- A request rate-limiting middleware and a profiling action filter
- OTP email over SMTP with MailKit
- Swagger UI for trying the endpoints

Controllers: `Attendance`, `Department`, `Employee`, `Login`, `Register`, `Users`, `Config`.

## Run it

```
dotnet restore
dotnet ef database update --project CIB
dotnet run --project CIB
```

Swagger is at `/swagger`.

Two things to change before running: the SQL Server connection string in `CIB/Program.cs` (it points at `Server=.` and a local database named `CIB`), and the `jwt` section in `CIB/appsettings.json`. The email sender in `CIB/Data/GmailService.cs` ships with placeholder credentials; put your own app password there or read it from configuration.
