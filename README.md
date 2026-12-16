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
│   │   │   ├── Catalog.UnitTests/
│   │   │   └── Catalog.IntegrationTests/
│   │   ├── Catalog.slnx
│   │   ├── Directory.Build.props
│   │   └── global.json
│   └── web/                  (Angular)
├── .env.example
├── .gitignore
├── docker-compose.yml
├── dotnet-tools.json
└── README.md      
```

## Prerequisites

- .NET SDK 10.0.x (pinned in `src/api/global.json`)
- Node.js LTS and npm
- Docker (SQL Server runs in a container)

## Architeture

Clean Architeture, dependencies point inward

| Project | Responsibility | References |
|---------|----------------|------------|
| Catalog.Domain | Entities and business rules | none |
| Catalog.Application | Services, DTOs (w/ validaton attributes), interfaces | Domain |
| Catalog.Infrastructure | EF Core, migrations, repositories, seeding | Application |
| Catalog.Api | Controllers, error handling, composition root | Application, Infrastructure |
| Catalog.UnitTests | Unit tests for the Application layer | Application |
| Catalog.IntegrationTests | Concurrency test against a real SQL Server | Infrastructure |


## Decisions and trade-offs

- **Monorepo with /api and /web:** one clone, one README
- **.NET 10 (LTS), pinned in "global.json":** longest support window and reproducible builds.
- **Controllers over Minimal APIs:** mature conventions ("[ApiController]", filters); controllers stay thin and delegate to services.
- **Separate projects per layer:** the compiler enforces the dependency direction.
- **Linux containers:** same mode as the SQL Server image, runs on any machine.
- **Transitive project references:** each project references only the layers whose types it uses.
- **Centralised build settings:** Directory.Build.props sets target framework, nullable reference types and warning-as-error for every project, so they can't differ apart.
- **2 Identifiers:** Id is the technical key; InternalReference (SKU) is the unique business key.
- **6-digit ID:** Used a database sequence instead of an Identity column so i can better apply the 6 digit limit in the ID, the trade-off being that there will be a limit numebr of them, 900000 (999999 - 100000 +1). When the limit is reached, an error would surface and production would monitor.
- **Insuficient Stock:** The API will return a 409 error (Conflict with the current state of the resource, in this case, the product stock)
- **Stock Update:** Used atomic conditional update so concurrent requests can't overdraw. Also means why there are no stock related rules/methods in the Domain, they're in the Application layer and the DB.
- **Product Update:** Used manual versioning token for PUT. a Guid concurrency token that only changes when the descriptive data is edited. The build in "rowversion" was initially thought, but then i realised the trade-off that a stock change also increments rowversion, so in some cases, PUT would return 409. The trade off is that any method that alters the descriptive fields will need to rotate the token.
- **Product Update/PUT excludes stock:** Only way to alter the stock is through the dedicated endpoints.
- **Update/PUT is a full replacement:** A blank (empty or white-spaced) description, erases the previous one.
- **Encapsulated Entity:** Private setters and validating constructor, Update only exists because PUT goes through the entity
- **DateTimeOffset in UTC + TimeProvider:** Timestamps are user and location neutral, injectable and testable.
- **Startup migrations:** For this development usecase, the API applies pending migrations on startup. In production, migrations should/would be applied as a sepãrate pipeline step
- **Connection String:** appsettings.Development.json (local only) holds the credentials for the database, matching the one in .env.example to minimize initial setup. appsettings.json has no connection string, so any other environments must supply the connection string.
- **Seed Data:** Hand written products so tests and examples are repeatable. Seeds only if table is empty.
- **DTOs as records:** Immutablerequest/response objects, entity neutral. 
- **Duplicate Reference Check:** For Create/update, this check (ExistsByReferenceAsync) is ran and outputs a 409 in case it does finds an existing reference matching the input.
- **List Endpoint:** Returns one page plus the total count, so it never loads every row, making lazy loading on the front-end a bit lighter.
- **Domain Exceptions:** business errors derive from DomainException, are mapped to HTTP status codes, returning ProblemDetails and logging them as warnings. Unexpected errors return generic 500 and are logged as errors without exposing details in the response. 
- **Optimistic concurrency (PUT):** the client send back the Version it read, the repository uses it as the original value so the "UPDATE (...) WHERE Version = @expected" makes the db do the check, mismatch is a 409.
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

### 4. Tests

```
cd src/api
dotnet test                                   # all tests (integration tests need the database from step 1)
dotnet test tests/Catalog.UnitTests           # unit tests only, no Docker needed
```


## API References

### GET			/api/products
**Responses**
- `200` paged response (list, page, pagesize, totalCount)
- `404` not found

### POST		/api/products
Creates a product. The `Id` is generated by the database.

**Body**
```json
{
  "internalReference": "LNS-100",
  "name": "Test lens",
  "price": 10.5,
  "description": "optional",
  "stock": 0
}
```
**Responses**
- `201` the created product, with a `Location` header
- `400` validation error (ProblemDetails)
- `409` the reference already exists


### GET			/api/products/{id}
**Responses**
- `200` the product
- `404` not found

### PUT			/api/products/{id}
```json
{
  "internalReference": "LNS-100",
  "name": "Test lens",
  "price": 10.5,
  "description": "optional",
  "version": "original version"
}
```
**Responses**
- `200` udpated product
- `400` validation error
- `404` not found
- `409` duplicate internalRef or stale version

### DELETE		/api/products/{id}
**Responses**
- `204` no content
- `404` not found

### POST 		/api/products/{id}/decrement-stock/{quantity} 
**Responses**
- `200` updated product
- `404` not found
- `400` (quantity less than 1)
- `409` not enough stock

### POST 		/api/products/{id}/add-to-stock/{quantity} 
**Responses**
- `200` updated product
- `404` not found
- `400` (quantity less than 1 OR mroe than max allowed)

### GET 		/api/products/search?name={name} 
**Responses**
- `200` the list
- `400` (blank parameter)

### GET 		/api/products/stock-level?min={min}&max={max} 
**Responses**
- `200` the list
- `400` (min less than 0 OR max less than min)



## Testing
### Unit tests
- 15, Application layer, fake repository via NSubstitute
### Integration test
- parallel decremtens against real DB.
- needs Docker running
- Creates test db (CatalogDb_Tests) and provides own conenction string



## Assumptions & limitations
- Price is required and > 0
- Stock defaults to 0 and is >= 0
- ID sequence exhaustion returns an error and production would monitor usage.
- SearchByName and GetByStockLevel have no pagianition and they're capped at 100 results.
- Prices are in a single currency (EUR); the API stores a plain decimal.

## Future Improvements
- Authentication
- Soft delete and an audit trail (after auth)
- Full-text search (a LIKE '%x%' can't use an index)
- Paging for search and stock-level
- API in docker-compose
- CI pipeline
