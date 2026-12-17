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
- Node.js v22.12+ LTS and npm
- Docker (SQL Server runs in a container)
- 

## Architecture

Clean Architecture, dependencies point inward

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
- **Transitive project references:** each project references only the layers directly beneath it.
- **Centralised build settings:** Directory.Build.props sets target framework, nullable reference types and warning-as-error for every project, so they can't differ apart.
- **2 Identifiers:** Id is the technical key; InternalReference (SKU) is the unique business key.
- **6-digit ID:** Used a database sequence instead of an Identity column so i can better apply the 6 digit limit in the ID, the trade-off being that there will be a limit number of them, 900000 (999999 - 100000 +1). When the limit is reached, an error would surface and production would monitor.
- **Insuficient Stock:** The API will return a 409 error (Conflict with the current state of the resource, in this case, the product stock)
- **Stock Update:** Used atomic conditional update so concurrent requests can't overdraw. Also means why there are no stock related rules/methods in the Domain, they're in the Application layer and the DB.
- **Product Update:** Used manual versioning token for PUT. A Guid concurrency token that only changes when the descriptive data is edited. SQLs "rowversion" was initially thought, but then i realised the trade-off that a stock change also increments rowversion, so in some cases, PUT would return 409. The trade off is that any method that alters the descriptive fields will need to rotate the token.
- **Product Update/PUT excludes stock:** Only way to alter the stock is through the dedicated endpoints.
- **Update/PUT is a full replacement:** A blank (empty or white-spaced) description, erases the previous one.
- **Encapsulated Entity:** Private setters and validating constructor, Update only exists because PUT goes through the entity
- **DateTimeOffset in UTC + TimeProvider:** Timestamps are user and location neutral, injectable and testable.
- **Startup migrations:** For this development usecase, the API applies pending migrations on startup. In production, migrations should/would be applied as a separate pipeline step
- **Connection String:** appsettings.Development.json (local only) holds the credentials for the database, matching the one in .env.example to minimize initial setup. appsettings.json has no connection string, so any other environments must supply the connection string.
- **Seed Data:** Hand written products so tests and examples are repeatable. Seeds only if table is empty.
- **DTOs as records:** Immutablerequest/response objects, entity neutral. 
- **Duplicate Reference Check:** For Create/update, this check (ExistsByReferenceAsync) is ran and outputs a 409 in case it does finds an existing reference matching the input.
- **List Endpoint:** Uses paging, returns one page plus the total count, so it never loads every row after the first page is populated.
- **Domain Exceptions:** business errors derive from DomainException, are mapped to HTTP status codes, returning ProblemDetails and logging them as warnings. Unexpected errors return generic 500 and are logged as errors without exposing details in the response. 
- **List paging inputs:** To normalize paging inputs, decided to clamp them due to being more user friendly. If a user somehow forces the page to be above what's available, an empty list is returned.
- **Components and state:** Standalone components with signals
- **Dev Proxy:** Dev proxy (proxy.conf.json) so no CORS setup is needed.
- **Styling:** PicoCSS chosen for no effort styling.
- **Currency:** Prices are in a single currency (EUR), the API stores a plain decimal.
- **Forms:** Typed reactive forms, with validation that mirrors the API limtis.
- **Error handling:** Error interceptor plus a banner, so errors are shown ina friendly way.
- **Concurrency Token:** Version is loaded with the product and sent back (concurrency).
- **Stock changes:** Stock can only be changhed through the buttons (-+) on the list.
- **Search:** To spare needless backend calls, search is debounced and uses switchMap, so old requests are canceled
- **Delete:** After hard delete, list laods from the server. Except if the search or filter are active.


## Running Locally


### 1. Database

Make sure Docker Desktop is running first
```
copy .env.example .env
docker compose up -d
```

### 2. Backend (ASP.NET core API)

```
dotnet dev-certs https --trust
dotnet run --project src/api/src/Catalog.Api --launch-profile https
```


### 3. Frontend (Angular)
API must be running. 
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
**Parameters**
- `page` 
- `pageSize` 
- `sortBy` (name, price or stock; default by id)
- `descending` (default: false)
**Responses**
- `200` paged response (list, page, pagesize, totalCount)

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
- `200` updated product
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
- `400` (quantity less than 1 OR more than max allowed)

### GET 		/api/products/search?name={name} 
**Responses**
- `200` the list
- `400` (blank parameter)

### GET 		/api/products/stock-level?min={min}&max={max} 
**Responses**
- `200` the list
- `400` (min less than 0 OR max less than min)



## Testing
###  Unit tests
- 15, Application layer, fake repository via NSubstitute
### Integration test
- parallel decremetns against real DB.
- needs Docker running
- Creates test db (CatalogDb_Tests) and provides own connection string



## Assumptions & limitations
### Backend
- Price is required and > 0
- Stock defaults to 0 and is >= 0
- ID sequence exhaustion returns an error and production would monitor usage.
- SearchByName and GetByStockLevel have no pagiantion and they're capped at 100 results.
- Product fields have a max limit:
	InternalReference  50 characters; 
	Name 200 characters;
	Description 2000 characters;
	Price > 0;
	Stock >=0.


### Frontend
- Only Name, Price and Stock are sortable and only possible in the default paged list (not filtered or searched lists).
- Default order is creation order (id). Sorting arrow only apear in one of the 3 column names described above after they're clicked.
- Search and the stock filter are unpaged (capped at 100 rows though) and can't be combined.
- Prices are shown in Euros.
- No front end tests


## Future Improvements
- Authentication
- Soft delete and an audit trail (after auth)
- Full-text search (a LIKE '%x%' can't use an index)
- Paging for search and stock-level
- API in docker-compose
- CI pipeline
