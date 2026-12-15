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
- **2 Identifiers:** Id is the technical key; InternalReference (SKU) is the unique business key.
- **6-digit ID:** Used a database sequence instead of an Identity column so i can better apply the 6 digit limit in the ID, the trade-off being that there will be a limit numebr of them, 900000 (999999 - 100000 +1). When the limit is reached, a 503 error with a ProblemDetails body would be returned by the API.
- **Insuficient Stock:** The API will return a 409 error (Conflict with the current state of the resource, in this case, the product stock)
- **Stock Update:** Used atomic conditional update so concurrent requests can't overdraw. Also means why there are no stock related rules/methods in the Domain, they're in the Application layer and the DB.
- **Product Update:** Used manual versioning token for PUT. a Guid concurrency token that only changes when the descriptive data is edited. The build in "rowversion" was initially thought, but then i realised the trade-off that a stock change also increments rowversion, so in some cases, PUT would return 409. The trade off is that any method that alters the descriptive fields will need to rotate the token.
- **Product Update/PUT excludes stock:** Only way to alter the stock is trough the dedicaded endpoints.
- **Update/PUT is a full replacement:** A blank (empty or white-spaced) description, erases the previous one.
- **Encapsulated Entity:** Private setters and validating constructor, Update only exists because PUT goes through the entity
- **DateTimeOffset in UTC + TimeProvider:** Timestamps are user and location neutral, injecable and testable.
- **Startup migrations:** For this development usecase, the API applies pending migrations on startup. In production, migrations should/would be applied as a seperate pipeline step
- **Connenction String:** appsettings.Development.json (local only) holds the credentials for the database, matching the one in .env.example to minimize initial setup. appsettings.json has no connection string, so any other environments must supply the connectiong string.
- **Seed Data:** Hand written products so tests and examples are repeatable. Seeds only if table is empty.
- **DTOs as records:** Immutablerequest/response objects, entity neutral. 
- **Duplicate Reference Check:** For Create/update, this check (ExistsByReferenceAsync) is ran and outputs a 409 in case it does finds an existing reference matching the input.
- **List Endpoint:** Returns one page plus the total count, so it never loads every row, making lazy loading on the front-end a bit lighter.
- **Domain Exceptions:** business errors derive from DomainException, are mapped to HTTP status codes, returning ProblemDetails and logging them as warnings. Unexpected errors return generic 500 and are logged as errors without exposing details in the response. 
- **Optimistic concurrency (PUIT):** the client send back the Version it read, the repository uses it as the original value so the "UPDATE (...) WHERE Version = @expected" makes the db do the check, mismatch is a 409.
- **List paging inputs:** To normalize paging inputs, decided to clamp them due to being more user friendly. If a user somehow forces the page to be above what's available, an empty list is returned.

## Running Locally


### 1. Database

Make sure Docker Desktop is tunning first
```
copy .env.example .env
docker compose up -d
```

### 2. Backend (ASP.NET core API)

```
dotnet run --project src/api/src/Catalog.Api
```


### 3. Frontend (Angular)
TODO
```
	cd src/web
    npm install
    npm start
```

### 4. Unit Tests
TODO
```
	cd src/api
    dotnet test
```


## API References

### GET			/api/products

### POST		/api/products

### GET			/api/products/{id}

### PUT			/api/products/{id}

### DELETE		/api/products/{id}

### POST 		/api/products/{id}/decrement-stock/{quantity} 

### POST 		/api/products/{id}/add-to-stock/{quantity} 

### GET 		/api/products/search?name={name} 

### GET 		/api/products/stock-level?min={min}&max={max} 


## Testing
TODO

## Assumptions & limitations
- Price is required and > 0
- Stock defaults to 0 and is >= 0
- ID sequence exhaustion returns 503 with ProblemDetails; the 900,000-ID pool is a known limit, and production would monitor usage.
- SearchByName and GetByStockLevel have no pagiantion and they're capped at 100 results.

## Future Improvements
TODO

