<p align="center">
  <img src="docs/images/readme-banner.png" alt="User Management project banner" width="100%">
</p>

<h1 align="center">User Management Web Application</h1>

<p align="center">
  A layered user-management application built with ASP.NET Web Forms, C#, Entity Framework 6 and Unity Dependency Injection.
</p>

<p align="center">
  <img alt="ASP.NET Web Forms" src="https://img.shields.io/badge/ASP.NET-Web%20Forms-512BD4?logo=dotnet&logoColor=white">
  <img alt="C Sharp" src="https://img.shields.io/badge/Language-C%23-68217A?logo=csharp&logoColor=white">
  <img alt="Entity Framework 6" src="https://img.shields.io/badge/ORM-Entity%20Framework%206-2C528C">
  <img alt="Unity" src="https://img.shields.io/badge/DI-Unity-2869FF">
  <img alt="Database" src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white">
</p>

---

## Overview

This project is a web-based user-management application developed with **ASP.NET Web Forms** and **C#**. It demonstrates a layered architecture in which the presentation, application logic, domain entities and data-access responsibilities are separated.

The application currently provides user registration and login, user listing, searching, editing and deleting. The users list supports **server-side pagination**, so the application requests only the records required for the selected page rather than loading the entire result set into the Web Forms page.

> This repository is a learning/project implementation. Review the security notes below before using it with real user accounts or deploying it publicly.

## Features

- **User registration** – create a user together with the related person information.
- **Authentication** – sign in using a username and password.
- **User listing** – display username, full name, email and role.
- **Search** – search users by username, full name or email.
- **Edit user** – update username and related person details.
- **Delete user** – remove a user and its associated person record.
- **Server-side pagination** – retrieve a page of records using `OrderBy`, `Skip` and `Take`.
- **Dependency injection** – resolve application services through Unity.
- **DTO-based communication** – transfer the data required by application and presentation layers without exposing the full entity model to the UI.
- **Custom UI theme** – shared responsive dark styling for the Web Forms pages.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main application language |
| ASP.NET Web Forms | Web presentation layer |
| .NET Framework | Application runtime |
| Entity Framework 6 | ORM and database access |
| SQL Server | Relational database |
| Unity | Dependency injection |
| LINQ | Query composition and filtering |
| HTML / CSS | Page structure and styling |

The exact Visual Studio and .NET Framework versions should be set to match the solution configuration in the repository.

## Architecture

The solution follows a four-layer separation:

```mermaid
flowchart TD
    UI["WebForms<br/>Presentation Layer"]
    APP["Application<br/>Use cases, interfaces, DTOs, exceptions"]
    DOMAIN["Domain<br/>User and Person entities"]
    DATA["Persistence<br/>EF6 DbContext and query implementations"]
    DB[("SQL Server")]

    UI --> APP
    APP --> DOMAIN
    DATA --> APP
    DATA --> DOMAIN
    DATA --> DB
```

### Layer responsibilities

| Layer | Responsibility |
|---|---|
| **WebForms** | Displays pages, receives user input, invokes application services and binds results to controls. |
| **Application** | Contains use cases, service interfaces, DTOs, search contracts, application exceptions and extensions. |
| **Domain** | Contains core entities such as `User` and `Person`. |
| **Persistence** | Implements data access using Entity Framework 6 and `AppDbContext`. |

### Request flow

For example, when the users page loads:

1. The WebForms page creates a `UserSearchDto` containing the search keyword, page number and page size.
2. The `GetAllUsers` application service prepares the search request.
3. `ISearchUsers` is implemented by the Persistence layer.
4. The query is filtered and ordered, then `Skip` and `Take` are applied.
5. The selected records are projected to `UserDto` and returned to the WebForms page.

## Server-side pagination

The users list uses database-side pagination.

The main query pattern is:

```csharp
return _searchUsers.Execute(CreateSearchRequest(request))
    .OrderBy(u => u.Id)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .Select(u => new UserDto
    {
        Id = u.Id,
        UserName = u.UserName,
        Role = u.Role,
        Person = new PersonDto
        {
            FullName = u.Person.FullName,
            Email = u.Person.Email
        }
    })
    .ToList();
```

- `OrderBy` provides a stable ordering for the pages.
- `Skip` skips records belonging to earlier pages.
- `Take` limits the result to the configured page size.
- `Select` projects the entity into the DTO required by the UI.
- `ToList` executes the composed query and materializes the result.

The total number of matching records is obtained separately through `GetCount`, allowing the GridView to calculate the number of pages.

For example, with a page size of 10:

| Requested page | Records skipped | Records returned |
|---:|---:|---:|
| 1 | 0 | Up to 10 |
| 2 | 10 | Up to 10 |
| 3 | 20 | Up to 10 |

The search filter is applied before counting and paging, so the page count corresponds to the filtered result set.

## Dependency injection

Unity is configured during application startup in `Global.asax.cs`.

The application registers the data-access abstraction and the service implementations. The Web Forms pages obtain their dependencies through the configured Web Forms activation mechanism.

The `Users` page uses property injection for its application services:

```csharp
[Dependency]
public IGetAllUsers GetAllUsers { get; set; }

[Dependency]
public IDeleteUser DeleteUser { get; set; }
```

This keeps the page's service dependencies explicit while avoiding service construction inside the page's event handlers.

## Main application pages

The application currently includes these pages:

| Page | Purpose |
|---|---|
| `Login.aspx` | User authentication |
| `Register.aspx` | New user registration |
| `Users.aspx` | User list, search, pagination and delete action |
| `EditUser.aspx` | Edit user and related person information |

### Screenshots

The banner above is an illustrative project graphic, not a capture of the running application. Add actual screenshots from your local application in this section when available.

Suggested screenshot files:

```text
docs/
└── images/
    ├── readme-banner.png
    ├── login.png
    ├── register.png
    ├── users-list.png
    └── edit-user.png
```

After adding the screenshots, you can display them here:

```markdown
![Login page](docs/images/login.png)
![Register page](docs/images/register.png)
![Users page](docs/images/users-list.png)
![Edit user page](docs/images/edit-user.png)
```

## Project structure

The solution is organized around these projects and responsibilities. Exact folder names may vary with the current solution:

```text
UserManagement/
│
├── UserManagement.WebForms/
│   ├── Content/
│   │   └── Site.css
│   ├── Login.aspx
│   ├── Register.aspx
│   ├── Users.aspx
│   ├── EditUser.aspx
│   ├── Global.asax
│   └── Web.config
│
├── UserManagement.Application/
│   ├── BaseInfo/
│   │   ├── Persons/
│   │   └── Users/
│   ├── DTOs/
│   ├── Exceptions/
│   ├── Extensions/
│   └── Interfaces/
│
├── UserManagement.Domain/
│   └── Entities/
│       ├── User.cs
│       └── Person.cs
│
└── UserManagement.Persistence/
    ├── BaseInfos/
    │   ├── Persons/
    │   └── Users/
    └── Data/
        └── AppDbContext.cs
```

## Getting started

### Prerequisites

Before running the project, make sure you have:

- Visual Studio with ASP.NET and .NET Framework development support.
- The .NET Framework version targeted by the solution.
- SQL Server or SQL Server LocalDB.
- NuGet package restore enabled.

### 1. Clone the repository

```bash
git clone https://github.com/<YOUR-USERNAME>/<YOUR-REPOSITORY>.git
```

Open the solution (`.sln`) file in Visual Studio.

### 2. Restore NuGet packages

Restore the packages used by the solution. In Visual Studio, use:

**Solution → Restore NuGet Packages**

### 3. Configure the database connection

Open the Web Forms project's `Web.config` and locate the connection string named `DefaultConnection`.

Set its value to match your SQL Server instance and database.

Example only — update the server and database names for your environment:

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=UserManagementDb;Integrated Security=True;MultipleActiveResultSets=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Do not commit private credentials or production connection strings to GitHub.

### 4. Create or update the database

This project uses Entity Framework 6. If migrations are included in the repository, open **Package Manager Console**, select the Persistence project as the appropriate default project, and run the migration commands that match the solution configuration.

Typical EF6 commands are:

```powershell
Enable-Migrations
Add-Migration InitialCreate
Update-Database
```

If migrations already exist, do not create `InitialCreate` again. Review the existing migrations and apply the pending ones with `Update-Database`.

### 5. Build and run

1. Set `UserManagement.WebForms` as the startup project.
2. Build the solution.
3. Run the application using IIS Express.
4. Open the registration page to create a test account.
5. Sign in and test the user list, search, edit, delete and pagination features.

## Configuration notes

- The application uses the `DefaultConnection` connection string.
- Unity registrations are configured in `Global.asax.cs`.
- The users page uses a page size of 10 in the current implementation.
- The shared UI stylesheet is located at `Content/Site.css`.

## Security considerations

This project is intended as a learning implementation. Before using it with real accounts or deploying it to production, review and improve the following:

- **Password storage:** use a modern salted password-hashing algorithm (for example, PBKDF2, bcrypt or Argon2). Do not store plaintext passwords.
- **Authentication:** use secure session handling, session expiration and appropriate cookie settings.
- **Authorization:** enforce permissions on the server for every protected operation; hiding UI controls is not sufficient.
- **Input validation:** validate and normalize all user input at the application boundary.
- **Error handling:** avoid exposing internal exception details to end users.
- **Database credentials:** keep secrets out of source control and use least-privilege database accounts.
- **HTTPS:** use HTTPS when deployed.

## Current scope and possible improvements

The current implementation focuses on user registration, authentication, user CRUD operations, searching, server-side pagination, layered separation and Unity-based dependency injection.

Potential future improvements include:

- Password hashing and password reset.
- Stronger role-based authorization.
- Automated unit and integration tests.
- Audit logging.
- More advanced filtering and sorting.
- Configuration through environment-specific settings.

## Contributing

Contributions and suggestions are welcome. For substantial changes, open an issue first to discuss the proposed improvement.

## License

No license has been specified for this repository yet. Add a `LICENSE` file and update this section if you intend to publish the project under an open-source license.

---

<p align="center">
  Built as a practical ASP.NET Web Forms and layered-architecture project.
</p>
