CI/CD Test
# EmployeeHub

EmployeeHub is a production-ready ASP.NET Core 8 Web API built with Clean Architecture, SQLite, Entity Framework Core, CQRS without MediatR, JWT authentication, and Swagger.

## Setup Instructions

1. Install .NET 8 SDK.
2. Open the solution in VS Code.
3. Restore packages:
   ```bash
   dotnet restore
   ```
4. Run the API:
   ```bash
   dotnet run --project EmployeeHub.Api
   ```

## VS Code Commands

- Run: `Ctrl+Shift+P -> .NET: Run` 
- Debug: `Ctrl+Shift+P -> .NET: Start Debugging`

## dotnet CLI Commands

```bash
dotnet restore
dotnet build
dotnet run --project EmployeeHub.Api
```

## EF Migration Commands

```bash
dotnet ef migrations add InitialCreate --project EmployeeHub.Infrastructure --startup-project EmployeeHub.Api
dotnet ef database update --project EmployeeHub.Infrastructure --startup-project EmployeeHub.Api
```

## Running Project

The API will start on `https://localhost:5001` (or the port shown by the CLI) and Swagger is available at `/swagger`.

## API Testing

Use Swagger UI or curl commands:

```bash
curl -X POST https://localhost:5001/api/v1/auth/login -H "Content-Type: application/json" -d '{"email":"admin@employeehub.com","password":"Admin@123"}'
```
