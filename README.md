# Event Management System

A web-based event management platform developed with **C#, ASP.NET MVC, Entity Framework, and SQL Server**. The application provides an integrated environment for managing events, venues, participant registrations, ticket categories, and ticket sales.

## Overview

Event Management System is designed to simplify event organization through a centralized platform with role-based access control. Administrators can manage events, venues, users, and ticketing operations, while registered users can explore events, register for participation, and manage their tickets.

The project combines backend functionality with a cinematic, modern web interface.

## Features

- **User Authentication:** User registration, login, logout, and role-based authorization.
- **Event Management:** Create, edit, delete, search, and filter events.
- **Venue Management:** Manage event venues and browse venue details.
- **Participant Management:** Event registration and participant tracking.
- **Ticket Management:** Ticket purchasing, ticket status tracking, and personal ticket management.
- **Ticket Categories:** Event-based ticket categories, pricing, and quantity management.
- **Admin Dashboard:** Centralized administration and reporting.
- **User Management:** Manage user accounts, roles, and account status.

## Tech Stack

| Technology | Purpose |
|---|---|
| C# | Backend development |
| ASP.NET MVC 5 | Web application framework |
| Entity Framework 6 | ORM and database operations |
| SQL Server / LocalDB | Database |
| ASP.NET Identity | Authentication and authorization |
| HTML5 & CSS3 | Frontend structure and styling |
| JavaScript & jQuery | Client-side interactions |
| Bootstrap 5 | Responsive UI |

## Architecture

The project follows the Model-View-Controller (MVC) architectural pattern.

- **Models:** Application entities and data structures.
- **Views:** Razor-based user interface.
- **Controllers:** Application endpoints and request handling.
- **Services:** Business logic and application operations.
- **Data:** Entity Framework database context and seed data.
- **ViewModels:** Data transfer and presentation models.

## Getting Started

### Prerequisites

- Windows
- Visual Studio
- .NET Framework 4.7.2 Developer Pack
- SQL Server LocalDB
- NuGet Package Manager

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/YOUR-USERNAME/Event-Management-System.git
   ```

2. Open `EventManagementSystemProject.sln` in Visual Studio.

3. Restore the NuGet packages.

4. Check the database connection string in `Web.config`.

5. Build the solution.

6. Run the application using IIS Express.

## Project Status

Developed as a software development project, with a focus on MVC architecture, database management, authentication, and event-related business operations.

## License

No license has been assigned to this project yet.
