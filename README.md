# Hotel Booking Mini-App

A mini web app for hotel bookings built with .NET 9, Clean Architecture, and Docker.

## Features
- **Authentication**: Register/login with ASP.NET Identity (Client/Admin roles).
- **Client**: View hotels/rooms, search by city/dates, book rooms, view bookings.
- **Admin**: CRUD for hotels/rooms, view all bookings, booking stats (Dapper).
- **Tech**: .NET 9, ASP.NET Core 9, EF Core, Dapper, MySQL, Tailwind/Bootstrap/Alpine.js, Docker.

## Setup
1. Clone repo.
2. Install .NET 9 SDK and Docker.
3. Open in Visual Studio, restore packages, and run migrations (Package Manager Console).
4. For Docker: Right-click docker-compose > Start.
5. Access at http://localhost:5000.

## Usage
- Pages: /LoginRegister, /Hotels, /Bookings, /Admin.

## Notes
- JWT stored in localStorage for auth.
- Stats use Dapper for aggregation.
- MediatR used for CQRS pattern.