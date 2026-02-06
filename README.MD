
# **AFC Backend – Fleet Management SaaS (Clean Architecture + DDD)**

AFC Backend is a scalable, modular backend for **Auto Fleet Cloud**, built using **Domain-Driven Design**, **Clean Architecture**, and modern **.NET 8** practices.  
The system provides a robust foundation for managing fleets, vehicles, drivers, locations, and maintenance operations.

---

## 🚀 **Technologies & Architecture**

| Layer | Description |
|-------|-------------|
| **Domain** | Pure domain logic: aggregates, entities, value objects, domain events, exceptions, repository interfaces. |
| **Application** | Business logic, use cases, CQRS patterns, DTOs, validation (in progress). |
| **Infrastructure** | EF Core, SQL Server, repository implementations, configurations, migrations, external services. |
| **API** | Minimal API / Controllers, DI setup, Swagger/OpenAPI, configuration. |
| **BackgroundJobs** | Optional background processing (Hangfire/Quartz) for scheduled tasks. |

The architecture follows strict **Clean Architecture** rules:

- Domain has **zero dependencies**
- Application depends only on Domain
- Infrastructure and API depend on Domain + Application
- All dependencies point **inward**

---

## 📁 **Project Structure**

```
AFC_backend.sln
│
├── AFC_backend.Domain
│   ├── Common (Entity, ValueObject, DomainEvent)
│   ├── DriverAggregate
│   ├── FleetAggregate
│   ├── VehicleAggregate
│   ├── MaintenanceAggregate
│   ├── LocationAggregate
│   ├── Enums
│   ├── Interfaces (IRepository, IVehicleRepository)
│   └── Exceptions
│
├── AFC_backend.Application
│   └── (CQRS, DTOs, Services – in progress)
│
├── AFC_backend.Infrastructure
│   ├── Persistence
│   │   ├── ApplicationDbContext.cs
│   │   ├── Configurations (EF Core)
│   │   └── Migrations
│   ├── Repositories
│   └── Services
│
└── AFC_backend.Api
    ├── Program.cs
    ├── appsettings.json
    ├── Swagger/OpenAPI
    └── launchSettings.json
```

---

## 🗄️ **Database & Migrations**

The project uses **Entity Framework Core** with **SQL Server**.

### Create a migration
```
cd AFC_backend.Infrastructure
dotnet ef migrations add InitialCreate -s ../AFC_backend.Api
```

### Apply migrations
```
dotnet ef database update -s ../AFC_backend.Api
```

---

## ▶️ **Running the Project**

### 1. Clone the repository
```
git clone https://github.com/RenataSrbljanin/auto-fleet-cloud-backend.git
```

### 2. Restore dependencies
```
dotnet restore
```

### 3. Run the API
```
cd AFC_backend.Api
dotnet run
```

The API will be available at:

- **https://localhost:5001**
- **http://localhost:5000**

Swagger UI:  
**https://localhost:5001/swagger**

---

## 🔌 **Dependency Injection**

Infrastructure services are registered via:

```
InfrastructureServiceRegistration.cs
```

Loaded in `Program.cs`:

```csharp
builder.Services.AddInfrastructure(builder.Configuration);
```

---

## 🧱 **Domain-Driven Design Concepts**

The domain layer includes:

- **Aggregates** (Vehicle, Fleet, Driver, Maintenance, Location)
- **Value Objects** (LicencePlate, Coordinates, VIN, etc.)
- **Strongly Typed IDs** (VehicleId, FleetId…)
- **Domain Events**
- **Repository Interfaces**
- **Custom Domain Exceptions**

Everything is organized by aggregate for clarity and scalability.

---

## 🧪 **Testing (Planned)**

- Unit tests for Domain and Application
- Integration tests for Infrastructure
- API tests (HTTP files / Postman)

---

## 📌 **Roadmap**

- [ ] Complete Application layer (CQRS + MediatR or custom use-case pattern)  
- [ ] Implement repository classes in Infrastructure  
- [ ] Add authentication (JWT / Azure AD)  
- [ ] Add BackgroundJobs (Hangfire)  
- [ ] Add Health Checks  
- [ ] Add Observability (Serilog + OpenTelemetry)  
- [ ] Add automated CI/CD (GitHub Actions)  


