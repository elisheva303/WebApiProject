# Shop Web API

A REST API for an online shop: users, categories, products and orders.
Built with ASP.NET Core (.NET 10), Entity Framework Core and SQL Server.

## Features

- **Product search** with a text filter, category filter, price range and paging
- **Server-side order totals**: the API calculates every order total from database prices
- **User accounts**: register, log in, view and update a user
- **Password strength scoring** (0–4) with zxcvbn
- **Interactive docs** with Swagger UI

## Quick start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server with the shop database

### 1. Configure the database

Set the connection string in `WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "ShopConnection": "Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;Integrated Security=True;Trust Server Certificate=True"
  }
}
```

### 2. Run the API

```bash
dotnet run --project WebApi
```

The API listens on `http://localhost:5251`, or on `https://localhost:7081` with the `https` launch profile.

### 3. Explore it

In the Development environment, you can open:

- Swagger UI: `http://localhost:5251/swagger`
- OpenAPI spec: `http://localhost:5251/openapi/v1.json`

## API reference

All routes start with `/api`. Request and response bodies are JSON, and field names are camelCase.

| Method | Route | Description | Success | Errors |
|--------|-------|-------------|---------|--------|
| `GET`  | `/api/Categories` | List all categories | `200` | |
| `GET`  | `/api/Products` | Search products (filters and paging) | `200` | |
| `POST` | `/api/Users` | Register a new user | `201` | `400` |
| `POST` | `/api/Users/Login` | Log in with email and password | `200` | `404` |
| `GET`  | `/api/Users/{id}` | Get a user by id | `200` | `404` |
| `PUT`  | `/api/Users/{id}` | Update a user | `200` | `400` |
| `GET`  | `/api/Orders/{id}` | Get an order by id | `200` | `404` |
| `POST` | `/api/Orders` | Place an order | `201` | `400` |
| `POST` | `/api/Password` | Score password strength | `200` | |

### Categories

```http
GET /api/Categories
```

```json
[ { "name": "Books" }, { "name": "Toys" } ]
```

### Products

```http
GET /api/Products?position=1&skip=10&desc=wood&categoryids=1&categoryids=3&minprice=20&maxprice=200
```

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `position` | int | yes | Page number. Starts at `1`. |
| `skip` | int | yes | Page size (items per page). |
| `desc` | string | no | Text the product description must contain. |
| `categoryids` | int, repeatable | no | One or more category ids. |
| `minprice` | int | no | Minimum price. |
| `maxprice` | int | no | Maximum price. |

Results are sorted by price, lowest first. The response holds the requested page only. It does not include the total number of matching products.

```json
[
  { "name": "Wooden train", "price": 45, "description": "Classic wooden toy train", "image": "train.jpg" }
]
```

### Users

**Register**: `POST /api/Users`

```json
{ "email": "dana@example.com", "password": "S3cure!Pass", "firstName": "Dana", "lastName": "Levi" }
```

The request must include a valid `email`, `password`, `firstName` and `lastName`. If a field is missing or invalid, the API returns `400` with the validation errors.

Response `201 Created`, with a `Location` header that points to the new user:

```json
{ "id": 7, "firstName": "Dana", "lastName": "Levi" }
```

**Log in**: `POST /api/Users/Login`

```json
{ "email": "dana@example.com", "password": "S3cure!Pass" }
```

The API returns `200` with the user (same shape as above), or `404` if the email or password is wrong.

**Get a user**: `GET /api/Users/{id}`. It returns `404` if no user has that id.

**Update a user**: `PUT /api/Users/{id}`. The body has the same fields as registration, and every field is replaced. The API returns `200` with an empty body.

> The API never returns a password.

### Orders

**Place an order**: `POST /api/Orders`

```json
{
  "date": "2026-12-21",
  "userId": 7,
  "products": [
    { "productId": 3, "quantity": 2 },
    { "productId": 5, "quantity": 1 }
  ]
}
```

> `orderId` and `totalPrice` are optional, and you do not need to send them. If you do, the API ignores them. The database creates the order id, and the API calculates the total from the product prices in the database.

Response `201 Created`, with a `Location` header that points to the new order:

```json
{
  "orderId": 42,
  "date": "2026-12-21",
  "totalPrice": 135,
  "userId": 7,
  "products": [
    { "productId": 3, "quantity": 2 },
    { "productId": 5, "quantity": 1 }
  ]
}
```

**Get an order**: `GET /api/Orders/{id}`

```json
{
  "id": 42,
  "date": "2026-12-21",
  "totalPrice": 135,
  "products": [ { "productName": "Wooden train", "quantity": 2 } ],
  "userName": "Dana Levi"
}
```

### Password strength

`POST /api/Password` takes a JSON string as the body:

```json
"S3cure!Pass"
```

The response is a score from `0` (very weak) to `4` (very strong):

```json
3
```

### Examples with curl

```bash
# Search products
curl "http://localhost:5251/api/Products?position=1&skip=10&minprice=20"

# Register
curl -X POST http://localhost:5251/api/Users \
  -H "Content-Type: application/json" \
  -d '{"email":"dana@example.com","password":"S3cure!Pass","firstName":"Dana","lastName":"Levi"}'

# Place an order
curl -X POST http://localhost:5251/api/Orders \
  -H "Content-Type: application/json" \
  -d '{"date":"2026-12-21","userId":7,"products":[{"productId":3,"quantity":2}]}'
```

## Project structure

Each request goes through the layers in this order:

```
Controller  →  Service  →  Repository  →  EF Core (SQL Server)
```

| Project | Role |
|---------|------|
| `WebApi` | Controllers, startup (`Program.cs`), AutoMapper profile, static front-end in `wwwroot` |
| `Service` | Business logic, such as order totals and password scoring |
| `Repositories` | Data access with EF Core (`shopContext`) |
| `DTOs` | Request and response contracts |
| `Entities` | Database entity models |
| `Tests` | Unit, integration and end-to-end tests |

## Configuration

| Setting | Location |
|---------|----------|
| Database connection | `ConnectionStrings:ShopConnection` in `WebApi/appsettings.json` |
| Logging | NLog, configured in `nlog.config`. Logs are written to `c:\temp`. |
| Environment | `ASPNETCORE_ENVIRONMENT`. Swagger is enabled only in `Development`. |

## Running the tests

```bash
dotnet test WebApi.slnx
```

| Suite | Tools |
|-------|-------|
| `UnitTests` | xUnit, Moq |
| `IntegrationTests` | API and repository tests on SQL Server LocalDB |
| `E2ETests` | Playwright with Microsoft Edge |

Each run creates a temporary database named `WebApiTests_<guid>` and deletes it at the end.
To use a server other than LocalDB, set the `TEST_SQL_SERVER` environment variable.

## Tech stack

ASP.NET Core 10 · EF Core (SQL Server) · AutoMapper · NLog · zxcvbn-core · Swashbuckle · xUnit · Moq · Playwright
