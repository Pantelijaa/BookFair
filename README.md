# CommunityHub

CommunityHub is a desktop application for managing residential and neighborhood
communities. It brings together the different actors of a local community —
building managers, residents, district coordinators, citizens and service
providers — into a single platform where they can manage buildings and
districts, request and grant access, organize events and assemblies, book shared
rooms and city objects, exchange help through classified ads, report problems,
handle budgets and donations, and review one another.

The project was built as a team assignment for the course **Software
Specification and Modeling (Specifikacija i modeliranje softvera) 2025/2026**,
following the provided project specification `Specifikacija projekta za petočlane timove - 2026.pdf`. 

## Tech Stack

- **.NET 10**
- **WPF (Windows Presentation Foundation)** — desktop UI, built with the MVVM pattern
- **PostgreSQL** — data storage
- **Npgsql** — PostgreSQL data access (raw SQL via repositories, no ORM)
- **AutoMapper** — mapping between domain entities and DTOs
- **Castle.Core** — dynamic proxies used for the transactional interceptor
- **Microsoft.Extensions.DependencyInjection / Logging** — DI container and logging

## Roles & Features

The application supports five user roles. All users log in through the same
login form; after authentication, the screen shown depends on the user's role.

### 1. Building Manager (`Upravnik zgrade`) &rarr; <a href="https://github.com/Pantelijaa" target="_blank">Pantelijaa</a>
- Register buildings (address, neighborhood, location, floors, apartments per floor, images).
- Review, filter, approve or reject building access requests; approval creates a resident membership.
- Create and manage shared rooms per building, including a per-room availability calendar.
- Handle shared-room booking requests, including automatic approval and proposing alternative date ranges when a room is not free.
- View classified-ad boards for their buildings with yearly/monthly statistics per category and current state.
- Schedule resident assemblies with themes, manage suggested themes, and track attendance.
- Review reported problems and mark them as "potentially resolved".
- Mobile-like UI
- English / Serbian Localization
- Light / Dark Themne

### 2. Building Resident (`Stanar`) &rarr; <a href="https://github.com/ndjuricic1" target="_blank">ndjuricic1</a>
- Browse and search all buildings by address, neighborhood and location.
- Submit and track building access requests (with duplicate-apartment warnings).
- Use the per-building help board: post classified ads offering/requesting help, with categories and date ranges, and get automatic matching of overlapping ads.
- Book help time slots from matching ads and receive notifications when someone books their ad.
- Request shared-room rentals, accept proposed schedule changes, and cancel pending requests.
- Report problems with priority levels and confirm resolution.
- Register and confirm attendance at assemblies and suggest assembly themes.

### 3. District Coordinator (`Koordinator kvarta`) &rarr; <a href="https://github.com/CodyTAA" target="_blank">CodyTAA</a>
- Register districts (name, description, streets with number ranges, location, images); each district starts with a budget of 0.
- Review, filter, approve or reject district access requests; approval creates a citizen membership.
- View citizen statistics per trust level and schedule welcome/motivation meetings with voting on dates.
- Book services offered by district servicers (per-hour or per-service pricing, with current price resolution).
- Reserve city objects (cinema, pool, amusement park, etc.) for group visits, with automatic free-slot lookup.
- Read anonymous citizen reviews and manage per-category budgets and expenses.
- Review district servicers (quality & communication scores plus a comment).

### 4. Citizen (`Građanin`) &rarr; <a href="https://github.com/vasopetrovic" target="_blank">vasopetrovic</a>
- Browse and search districts by name, address and location.
- Submit and track district access requests (with automatic membership when the home address matches a district street).
- Organize events (with required volunteers and item lists), volunteer for events, and confirm volunteer attendance.
- Accumulate an automatic **trust record** (New / Inactive / Active / Distinguished / Trusted) based on organized/volunteered events.
- Vote on meeting dates and express interest in city objects, with reservation statistics and history.
- Review the district coordinator and make donations toward specific budget categories.

### 5. District Servicer (`Serviser kvarta`) &rarr; <a href="https://github.com/srkicp3" target="_blank">srkicp3</a>
- Register the services they offer (name, description, price list with valid date ranges, billing type, location, work images).
- Use servicer forums per location: open/close forums, comment, and react (like/dislike) to comments.
- View and fulfill scheduled services, update price lists, and see statistics on completed services.
- Request time off (with an approval flow and automatic substitute lookup for urgent leave).
- Receive notifications about leave and substitutions, read coordinator reviews, and have reviews transferred to substitutes.

## Project Structure

```
CommunityHub/
├── src/
│   ├── CommunityHub.Application/   # Business logic & data access
│   └── CommunityHub.Ui/            # WPF user interface (MVVM)
└── CommunityHub.slnx
```

### CommunityHub.Application

Organized following a clean-architecture style, split into API, Core and
Infrastructure layers.

- **API/**
  - `Dtos/` — data transfer objects exchanged with the UI.
  - `Public/` — public service interfaces (`I...Service`) the UI depends on.
  - `StartupConfiguration.cs` — `ConfigureApplicationModule()` extension that wires up the whole module for DI.
- **Core/**
  - `Domain/` — domain entities (Building, District, Assembly, Event, Advertisement, Donation, etc.) and `RepositoryInterfaces/`.
  - `UseCases/` — application services implementing the public interfaces.
  - `Mappers/` — AutoMapper profiles.
  - `ReadModels/` — read-optimized models for queries/statistics.
  - `Attributes/` — e.g. `[Transactional]` to mark transactional service methods.
- **Infrastructure/**
  - `Database/PostgresConnection.cs` — creates connections from `appsettings.json`.
  - `Database/Repositories/` — Npgsql repository implementations.
  - `Database/Scripts/` — `database.sql` (schema) and `seed.sql` (test data).
  - `Session/` — `IDbSession` / `PostgresSession` for connection & transaction scope.
  - `Interceptor/` — Castle-based `TransactionInterceptor` that wraps `[Transactional]` methods in a DB transaction.

### CommunityHub.Ui

WPF front-end following the MVVM pattern.

- `ViewModels/` — view models grouped by role (`Manager`, `Resident`, `Coordinator`, `Citizen`) plus a shared `Base/`.
- `Views/` — XAML windows and pages grouped by role.
- `Services/` — UI-side services (navigation, dialogs, session, etc.).
- `Converters/` — WPF value converters.
- `Localization/` — resource-based localization (`Strings.resx`, `Strings.en-US.resx`) with a `TranslateExtension` markup extension.
- `Themes/` — shared styles and resource dictionaries.

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- A running **PostgreSQL** server at `localhost:5432`
- Windows (WPF is Windows-only)

### 1. Configure the database connection
Edit the connection string in
`src/CommunityHub.Application/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=communityhub;Username=postgres;Password=postgres"
  }
}
```

### 2. Create the schema and seed data
Run the SQL scripts against your PostgreSQL database, in order:

```bash
psql -U postgres -d communityhub -f src/CommunityHub.Application/Infrastructure/Database/Scripts/database.sql
psql -U postgres -d communityhub -f src/CommunityHub.Application/Infrastructure/Database/Scripts/seed.sql
```

> Run `database.sql` **before** the first launch, and `seed.sql` afterwards to
> populate the database with test data.

### 3. Build and run

```bash
dotnet build CommunityHub.slnx
dotnet run --project src/CommunityHub.Ui/CommunityHub.Ui.csproj
```

You can also open `CommunityHub.slnx` in Visual Studio (2022+/with .NET 10
support), set `CommunityHub.Ui` as the startup project, and run it.

## Architecture Notes

- **Layered / clean architecture:** the UI depends only on the `API/Public`
  service interfaces; concrete implementations live in `Core/UseCases` and are
  wired through DI in `StartupConfiguration`.
- **Repository pattern over raw SQL:** all persistence goes through repository
  interfaces implemented with Npgsql — no ORM.
- **Declarative transactions:** service methods annotated with `[Transactional]`
  are automatically wrapped in a database transaction
  `TransactionInterceptor`, using the shared `IDbSession`.
- **MVVM:** views bind to role-scoped view models; navigation and cross-cutting
  concerns are handled by UI services.
