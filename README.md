# Product Catalog (ASP.NET Core & Angular)

Fullstack app for managing products and stock levels, built with Asp.NET Core, EF Core and Angular



## Repository Structure 

```
product-catalog-dotnet-angular/
├── src/
│   ├── api/
│   │   ├── src/
│   │   │   ├── Catalog.Domain/
│   │   │   ├── Catalog.Application/
│   │   │   ├── Catalog.Infrastructure/
│   │   │   └── Catalog.Api/
│   │   ├── tests/
│   │   │   └── Catalog.UnitTests/
│   │   └── Catalog.slnx
│   └── web/                  (Angular)
├── .gitignore
├── README.md
└── docker-compose.yml        (LATER)
```

## Prerequisites

- .NET SDK 10.0.x (pinned in `src/api/global.json`)
- Node.js LTS and npm
- Docker (SQL Server runs in a container) - TODO

## Architeture

Clean Architeture, dependencies point inward

| Project | Responsibility | References |
|---------|----------------|------------|
| Catalog.Domain | Entities and business rules | none |
| Catalog.Application | Services, DTOs, validators, interfaces | Domain |
| Catalog.Infrastructure | EF Core, migrations, repositories | Application |
| Catalog.Api | Controllers, error handling, composition root | Application, Infrastructure |
| Catalog.UnitTests | Unit tests for the Application layer | Application |


## Decisions and trade-offs

- **Monorepo with /api and /web:** one clone, one README
- **.NET 10 (LTS), pinned in "global.json":** longest support window and reproducible builds.
- **Controllers over Minimal APIs:** mature conventions ("[ApiController]", filters); controllers stay thin and delegate to services.
- **Separate projects per layer:** the compiler enforces the dependency direction.
- **Linux containers:** same mode as the SQL Server image, runs on any machine.
- **Transitive project references:** each project references only the layers whose types it uses.
- **Centralised build settings:** Directory.Build.props sets target framework, nullable reference types and warning-as-error for every project, so they can't differ apart.







## Running Locally
(TODO)
### 1. Backend (ASP.NET core api)


### 2. Frontend (Angular)
	cd src/web
    npm install
    npm start

### 3. Unit Tests
	cd src/api
    dotnet test

