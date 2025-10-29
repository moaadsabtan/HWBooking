# HotelBooking API - Repository Pattern + UnitOfWork + Service Layer
This scaffold implements a backend focused on Clean OOP, Repository pattern, UnitOfWork, and Service Layer.

## Quick start
- Requires .NET 8 SDK and PostgreSQL (or adapt connection string).
- Update connection string in appsettings or use environment variable.
- Run migrations (dotnet-ef) and start the API:
  - dotnet ef migrations add Initial -o Data/Migrations
  - dotnet ef database update
  - dotnet run

## Notes
- Seeded 3 rooms in OnModelCreating.
- Use header `X-User` to simulate identity for demo requests.
