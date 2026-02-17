# Camel Registry API

This repository contains a backend REST API developed as a take-home assignment. It is built with **.NET 10** using the **Minimal API** architecture to manage a registry of camels.

## Technologies & Tools
* **Framework:** .NET 10 (ASP.NET Core Minimal API)
* **Database:** SQLite
* **ORM:** Entity Framework Core
* **Validation:** FluentValidation
* **Testing:** xUnit & EF Core InMemory Database
* **Documentation:** Swagger / OpenAPI

## Key Features
* **Clean Architecture:** No traditional Controllers; uses modern Minimal API endpoints.
* **Auto-Provisioning:** The SQLite database (`camels.db`) is automatically generated upon the first run using `db.Database.EnsureCreated()`. No manual migration is required.
* **Elegant Validation:** Business rules (e.g., hump count must be 1 or 2) are enforced using **FluentValidation** integrated via an `IEndpointFilter`. This keeps the endpoint logic clean and adheres to the DRY principle.
* **Interactive UI:** Fully documented endpoints available via Swagger UI.
* **Unit Tested:** Includes comprehensive tests for both the validation logic and the CRUD operations using the AAA (Arrange, Act, Assert) pattern.

## Getting Started
1. Clone the repository to your local machine.
2. Open the solution in **Visual Studio 2022**.
3. Set `CamelRegistry` as the startup project and run it (F5).
4. The browser will automatically open the Swagger UI at `https://localhost:<port>/swagger` where you can easily test the CRUD endpoints.

*Note: The local SQLite database file will be created automatically in the project's root folder when the application starts.*
