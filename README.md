# Hotel Booking Mini-App

A mini web app for hotel bookings built with .NET 9, Clean Architecture, and Docker.

## Features
- **Authentication**: Register/login with ASP.NET Identity (Client/Admin roles).
- **Client**: View hotels/rooms, search by city/dates, book rooms, view bookings.
- **Admin**: CRUD for hotels/rooms, view all bookings, booking stats (Dapper).
- **Tech**: .NET 9, ASP.NET Core 9, EF Core, Dapper, MySQL, Tailwind/Bootstrap/Alpine.js, Docker.

## Notes
- JWT stored in localStorage for auth.
- Stats use Dapper for aggregation.
- MediatR used for CQRS pattern.
