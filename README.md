# Unit Conversion API

## Overview

Unit Conversion API is a RESTful ASP.NET Core Web API that converts numerical values between different units of measurement.

The solution is designed using a layered architecture with clear separation of concerns through controllers, services, and repositories. While unit definitions are currently maintained in code for simplicity, the architecture supports future expansion to hundreds of units and conversion categories.

## Features

* RESTful ASP.NET Core Web API
* Swagger/OpenAPI documentation
* Dependency Injection
* Repository Pattern
* Service Layer abstraction
* CORS configuration support
* HTTPS enabled
* Extensible conversion engine

### Supported Conversion Categories

* Length
* Temperature
* Weight / Mass

Additional categories can be added with minimal changes to the existing architecture.

---

## Architecture

The solution follows a layered design:

```text
UnitConversions
│
├── Controllers
│   └── API Endpoints
│
├── Services
│   ├── IConversionService
│   └── ConversionService
│
├── Repositories
│   ├── IUnitRepository
│   └── UnitRepository
│
├── Models
│
├── Program.cs
│
└── README.md
```

### Responsibilities

#### Controllers

Responsible for:

* Receiving HTTP requests
* Validating input
* Returning API responses

#### Services

Responsible for:

* Conversion business logic
* Unit validation
* Conversion calculations

#### Repository

Responsible for:

* Providing unit definitions
* Providing conversion metadata
* Isolating data access concerns from business logic

---

## Technologies Used

* ASP.NET Core (.NET 8)
* C#
* Swagger / OpenAPI
* Dependency Injection
* Repository Pattern

---

## Running the Project Locally

### Prerequisites

Install:

* .NET 8 SDK or later
* Visual Studio 2022 / Visual Studio Code / Rider

Verify installation:

```bash
dotnet --version
```

### Clone Repository

```bash
git clone https://github.com/kswap006/UnitConversions.git
cd UnitConversions
```

### Restore Packages

```bash
dotnet restore
```

### Build Project

```bash
dotnet build
```

### Run Project

```bash
dotnet run
```

The application will start and display the listening URL in the console.

---

## API Documentation

Swagger UI is available in Development mode.

After running the application, navigate to:

```text
https://localhost:<port>
```

Swagger UI is configured as the application root page.

OpenAPI specification:

```text
/swagger/v1/swagger.json
```

---

## Configuration

### CORS

Allowed origins are configured through application configuration.

Example:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://localhost:3000"
    ]
  }
}
```

This allows frontend applications to communicate with the API while maintaining controlled access.

---

## Design Decisions

### 1. Repository Pattern

Unit definitions and conversion metadata are abstracted behind a repository interface.

Benefits:

* Easier maintenance
* Improved testability
* Clear separation of concerns
* Supports future migration to database-backed storage

### 2. Service Layer

All conversion logic is encapsulated within the service layer.

Benefits:

* Thin controllers
* Centralized business logic
* Easier unit testing

### 3. Dependency Injection

The application uses ASP.NET Core's built-in dependency injection container.

Registered services:

* IUnitRepository
* IConversionService

This promotes loose coupling and maintainability.

### 4. Swagger Integration

Swagger/OpenAPI support is included to:

* Simplify API exploration
* Improve developer experience
* Enable quick testing of endpoints

---

## Assumptions

* Conversion definitions are maintained in code.
* All supported units are predefined.
* Conversion requests are validated before execution.
* Unsupported units return validation errors.

---

## Trade-Offs

For this implementation, simplicity and clarity were prioritized over additional infrastructure.

### Current Approach

* Hardcoded unit definitions
* In-memory conversion metadata
* No external database dependency

### Benefits

* Easy to understand
* Fast execution
* Simple local setup
* Minimal operational overhead

### Future Enhancements

For a production-scale system, the following improvements could be implemented:

* Database-backed unit management
* Dynamic unit administration
* Caching layer
* API versioning
* Unit and integration tests
* Docker support
* CI/CD pipeline
* Authentication and authorization
* Monitoring and observability

---

## Future Scalability

The architecture was intentionally designed to support:

* Hundreds of units
* Additional conversion categories
* External configuration sources
* Persistent storage
* Multiple developers working on the same codebase

This allows the application to evolve without requiring significant architectural changes.

---

## Author

Technical assessment project implemented using ASP.NET Core Web API and C#.


## API Endpoint

### Convert Units

Converts a numerical value from one unit to another within the same conversion category.

**Endpoint**

```http
POST /api/convert
```

### Request

```json
{
  "value": 100,
  "fromUnit": "m",
  "toUnit": "ft"
}
```

### Successful Response

```json
{
  "value": 100,
  "fromUnit": "m",
  "toUnit": "ft",
  "result": 328.084,
  "category": "Length"
}
```

### Error Response

```json
{
  "error": "Unknown unit 'xyz'"
}
```

or

```json
{
  "error": "Cannot convert between different unit categories"
}
```

### HTTP Status Codes

| Status Code | Description                                                |
| ----------- | ---------------------------------------------------------- |
| 200         | Conversion completed successfully                          |
| 400         | Invalid request, unknown units, or incompatible categories |

---

## Example Conversions

### Length

```json
{
  "value": 10,
  "fromUnit": "m",
  "toUnit": "ft"
}
```

### Temperature

```json
{
  "value": 100,
  "fromUnit": "c",
  "toUnit": "f"
}
```

### Weight / Mass

```json
{
  "value": 5,
  "fromUnit": "kg",
  "toUnit": "lb"
}
```

---

## Key Design Decisions

### Layered Architecture

The application follows a layered architecture to maintain clear separation of concerns:

* Controller Layer

  * Handles HTTP requests and responses
  * Performs request validation
  * Returns appropriate HTTP status codes

* Service Layer

  * Contains all conversion business logic
  * Validates conversion rules
  * Performs calculation operations

* Repository Layer

  * Stores and retrieves supported unit definitions
  * Provides conversion metadata
  * Can be replaced by a database implementation in the future

### Logging

Structured logging is implemented using ASP.NET Core's built-in logging framework.

Examples of logged events include:

* Successful conversions
* Validation failures
* Unexpected application errors

This improves observability and troubleshooting in production environments.

### Error Handling

The API uses a custom `ConversionException` to represent business validation failures.

Benefits:

* Consistent error responses
* Cleaner controller implementation
* Easier maintenance and testing

### Scalability Considerations

Although conversion definitions are currently stored in memory, the architecture supports future enhancements such as:

* Database-backed unit management
* Dynamic conversion configuration
* Caching frequently used conversion data
* API versioning
* Distributed deployment
* CI/CD integration
