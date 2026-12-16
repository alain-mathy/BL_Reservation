## ResourceBooking Platform

A full-stack resource booking web application built with Blazor Auto (.NET), Entity Framework Core, and Bootstrap 5. 

Users can browse available rooms, shared equipment, and company vehicles, check operating hours, and schedule single or recurring reservations through an interactive weekly calendar with real-time conflict detection.

## Features


1. **Authentication & Security**

    • Custom Cookie Authentication (without ASP.NET Core Identity) with seamless Server-to-WebAssembly state persistence (PersistingServerAuthenticationStateProvider & PersistentClientAuthenticationStateProvider).

    • OWASP-Compliant Password Hashing using PBKDF2 with HMAC-SHA512 (350,000 iterations, 256-bit salt, 512-bit key) and constant-time comparison.

    • Role-Based Access Control (RBAC) separating Admin and User permissions.

    • Email Verification, Account Recovery & Password Reset via 6-digit time-limited codes sent through Migadu SMTP.

    • Predictive Address Autocomplete integrated into user registration and profile management using the OpenStreetMap Photon API.

2. **Resource & Schedule Management**

    • Multi-Category Resources: Manage Room, Equipment, and Vehicle entries with capacity, location, identifier (room number / license plate), and active/inactive status.

    • Per-Resource Operating Hours: Configure daily open/close times and closed days (Monday through Sunday) for each resource.

    • Interactive Weekly Calendar:
        
        • Filter by resource or view all active resources simultaneously.
        • Visual indication of closed days and non-operating hours.
        • Click any available time slot to book immediately.
        • Inspect booking details and cancel single occurrences or entire recurring series.

    • Recurring Reservations & Conflict Detection:
        
        • Supports Daily, Weekly, and Monthly recurrence rules with customizable intervals and end dates.
        • Server-side validation checks operating hours and detects overlapping bookings across every generated occurrence before persisting.

    • Admin Dashboard & Grids: Powered by QuickGrid with sorting, pagination, search filters, and soft-delete user management.

## Tech Stack

• Framework: .NET / Blazor Web App (InteractiveAuto render mode)

• Architecture: Shared Contracts (Enums, DTOs, Interfaces) + Dual Service Implementations (Server direct EF Core / Client HTTP API Controllers)

• Database & ORM: Entity Framework Core with IEntityTypeConfiguration

• UI & Styling: Bootstrap 5, Bootstrap Icons, Microsoft.AspNetCore.Components.QuickGrid, custom Toast Notification system

• External Integrations: Migadu SMTP (System.Net.Mail), Photon Geocoding API


## Prerequisites

• SQL Server (or your configured EF Core database provider)

• A Migadu email account (or compatible SMTP server) for verification codes

## Configuration

1. Configure Connection String & SMTP Settings

    Add your database connection string and Migadu credentials to BL_Reservation/appsettings.Development.json
    ```json
    {
    "ConnectionStrings": {
        "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BL_Reservation_DB;Trusted_Connection=True;TrustServerCertificate=True"
    },

    "EmailSettings": {
        "Host": "smtp.migadu.com",
        "Port": 587,
        "Username": "no-reply@yourdomain.com",
        "Password": "your-smtp-password",
        "From": "no-reply@yourdomain.com"
    }
    }
    ```

2. Apply Database Migrations

    * **Via .NET CLI** :
        ```bash
        dotnet ef migrations add InitialCreate --project BL_Reservation
        dotnet ef database update --project BL_Reservation
        ```
   * **Ou via Package Manager Console** :
     ```powershell
     Add-Migration InitialCreate
     Update-Database
     ```

## Default Seed Account

The database initial seed creates the Admin and User roles along with a default administrator account:
 
1. Admin user

    • Email: admin@admin.com

    • Password: Test1234?

    Security Note: Change the default administrator password immediately after logging in for the first time in a production environment.

2. Role

    ```json
    builder.HasData(
        new Role
        {
            Id = (int)UserRole.Admin,
            Name = nameof(UserRole.Admin),
            Description = "Full system access and resource management"
        },
        new Role
        {
            Id = (int)UserRole.User,
            Name = nameof(UserRole.User),
            Description = "Standard user able to book resources"
        }
    );
    ```

## License

This project is provided for educational and internal organizational use.