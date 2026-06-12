# RestoOrderAPI

## Overview

RestoOrderAPI is a RESTful Web API developed using ASP.NET Core 8 and Entity Framework Core for restaurant management. The system allows users to browse menu items, place orders, make reservations, submit reviews, and manage restaurant data through secure API endpoints.

---

## Features

* JWT Authentication & Authorization
* User Management
* Category Management
* Menu Item Management
* Order Management
* Reservation Management
* Review Management
* Reports & Statistics
* Pagination, Sorting & Filtering
* Repository Pattern
* AutoMapper
* Dependency Injection
* Global Exception Handling
* Request & Response Logging
* Third-Party Currency API Integration
* Unit Testing with xUnit and Moq
* Swagger API Documentation

---

## Technologies

* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* AutoMapper
* JWT Authentication
* Swagger / OpenAPI
* Serilog
* xUnit
* Moq

---

## Project Architecture

The solution follows a layered architecture:

* **RestoOrderAPI.API** – Controllers, Middleware, API Configuration
* **RestoOrderAPI.Application** – DTOs, Services, AutoMapper Profiles
* **RestoOrderAPI.Core** – Entities, Interfaces, Enums
* **RestoOrderAPI.Infrastructure** – Repositories, Database Context, External Services
* **RestoOrderAPI.Tests** – Unit Tests

---

## Database Setup

Update the connection string inside:

```json
appsettings.json
```

Apply database migrations:

```bash
dotnet ef database update
```

---

## Running the Application

Build the project:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

Swagger UI:

```text
https://localhost:7202/swagger
```

---

## Authentication

1. Register a new user
2. Login using email and password
3. Copy the generated JWT token
4. Open Swagger
5. Click **Authorize**
6. Enter:

```text
Bearer YOUR_TOKEN_HERE
```

---

## Logging

The application uses **Serilog** for logging requests, responses, and exceptions.

Log files are automatically stored in:

```text
Logs/log-yyyyMMdd.txt
```

The Logs folder is excluded from GitHub through `.gitignore`.

---

## Third-Party API Integration

The application integrates with a public Currency Exchange API using `HttpClient` and Dependency Injection.

Endpoint:

```text
GET /api/reports/currency
```

---

## Testing

Unit tests are implemented using:

* xUnit
* Moq
* Entity Framework InMemory Database

Covered components:

* AuthService
* PasswordHasher
* UserRepository
* CategoryRepository
* MenuItemRepository
* UsersController
* CategoriesController
* MenuItemsController
* OrdersController
* ReservationsController
* ReviewsController

Run tests:

```bash
dotnet test
```

---
