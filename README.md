# Casino Web Application

Educational casino web application developed using ASP.NET Core MVC and C#. The application demonstrates layered architecture, authentication, authorization, Entity Framework Core, and responsive web design.

The website simulates a casino environment where registered users can play games using virtual tokens. No real money is involved, and the project was created solely for educational purposes.

## Features

- User registration and login
- ASP.NET Core Identity authentication
- Role-based authorization
- Administrator area for content management
- CRUD operations
- Virtual token system
- Multiple casino-style games
- User statistics
- Responsive user interface
- Server-side validation
- Entity Framework Core (Code First)
- Database migrations
- Layered MVC architecture

## Technologies

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- Bootstrap
- HTML
- CSS
- JavaScript

## Project Structure

The application follows a layered architecture with separated responsibilities:

- **Casino** – Presentation layer (MVC)
- **Casino.Application** – Business logic and services
- **Casino.Infrastructure** – Database access and infrastructure
- **Domain** – Domain models and entities

Business logic is implemented through services while Entity Framework Core is used for database access.

## Running

Configure the database connection in:

```
appsettings.json
```

Apply the database migrations.

Run the application using:

```bash
dotnet run
```

or start it directly from Visual Studio.

## Notes

The application simulates a casino environment using virtual tokens only. It does not involve real money, online gambling, betting, or financial transactions.

This project was created solely for educational purposes as a software engineering demonstration.