# Student Management System – Four-Tier Architecture

A Student Management RESTful Web API built using **ASP.NET Core Web API (.NET 10)** and **Four-Tier Architecture**.

## Project Overview

This project demonstrates a scalable and maintainable backend application using Four-Tier Architecture. It manages student records and implements authentication, authorization, centralized exception handling, logging, and advanced data retrieval features.

## Architecture

The solution is divided into four projects:

1. **StudentManagement.API** – Handles HTTP requests, controllers, middleware, and API configuration.
2. **StudentManagement.BLL** – Contains business logic and service layer.
3. **StudentManagement.DAL** – Handles database operations using Entity Framework Core and Repository Pattern.
4. **StudentManagement.Common** – Contains shared models, DTOs, and common utilities.

## Technologies Used

- C#
- ASP.NET Core Web API (.NET 10)
- SQL Server
- Entity Framework Core
- Repository Pattern
- Dependency Injection
- JWT Authentication
- Role-Based Authorization
- Serilog
- Swagger / OpenAPI
- Postman
- Visual Studio 2026

## Features

- Student CRUD Operations
- Four-Tier Architecture
- Repository and Service Pattern
- Entity Framework Core Integration
- JWT Authentication
- Role-Based Authorization
- Global Exception Handling Middleware
- Logging using Serilog
- Pagination
- Search
- Filtering
- Sorting
- Standard API Response Structure
- Swagger API Documentation

## Authorization

The application uses JWT-based authentication and role-based authorization.

- **User Role:** Can access GET student endpoints.
- **Admin Role:** Can access GET, POST, PUT, and DELETE student endpoints.

## Database

- Database: `StudentManagementFourTierDB`
- Database Server: SQL Server LocalDB
- ORM: Entity Framework Core

## Getting Started

### Prerequisites

- Visual Studio 2026
- .NET 10 SDK
- SQL Server LocalDB
- SQL Server Management Studio (SSMS)
- Entity Framework Core CLI tool (`dotnet-ef`)

### Setup Instructions

1. Clone the repository:

   ```bash
   git clone https://github.com/Yash08official/Student-Management-Four-Tier.git
   ```

2. Open `StudentManagementFourTier.slnx` in Visual Studio.

3. Configure the SQL Server connection string in `StudentManagement.API/appsettings.json` for your local SQL Server LocalDB instance.

4. Configure the JWT signing key securely using .NET User Secrets. Do not commit real secrets or passwords to GitHub.

5. From the repository root folder, apply the Entity Framework Core migrations:

   ```bash
   dotnet ef database update --project StudentManagement.DAL --startup-project StudentManagement.API
   ```

6. Build and run the `StudentManagement.API` project.

7. Open Swagger UI to explore and test the API endpoints.

## API Testing

The API endpoints were tested using:

- Swagger UI
- Postman

Authentication, authorization, CRUD operations, pagination, search, filtering, and sorting were tested.

## Project Status

Core project implementation and API testing completed.

**Note:** Unit testing using xUnit and Moq was intentionally skipped as part of the learning scope.

## Author

**Yash Wasankar**

GitHub: [Yash08official](https://github.com/Yash08official)
