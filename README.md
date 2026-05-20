# dotnet-exception-handling-demo

Global exception handling implementation for ASP.NET Core APIs using middleware pipeline, 
RFC 7807 ProblemDetails standard, and Serilog structured logging.

---

## Purpose

Demonstrates how to handle exceptions globally in a single place without try-catch 
blocks scattered across controllers, while producing standardized error responses 
and structured logs.

---

## Technologies

- .NET 10
- ASP.NET Core Web API
- Serilog
- RFC 7807 ProblemDetails

---

## Architecture Overview
Request
→ GlobalExceptionHandlerMiddleware   ← catches all exceptions
→ Controller
→ Domain Layer                   ← throws BusinessException
← Controller
← GlobalExceptionHandlerMiddleware   ← formats response
Response

### Exception Hierarchy
BusinessException (abstract)
├── NotFoundException   → 404
├── ValidationException → 400
└── ConflictException   → 409
Exception (unhandled)   → 500 (detail hidden from user)

---

## Project Structure
src/
├── ExceptionHandling.Api/
│   ├── Controllers/
│   │   └── TestController.cs
│   ├── Extensions/
│   │   ├── ApplicationBuilderExtensions.cs
│   │   └── HostBuilderExtensions.cs
│   ├── Middleware/
│   │   └── GlobalExceptionHandlerMiddleware.cs
│   └── Program.cs
└── ExceptionHandling.Domain/
    └── Exceptions/
        ├── BusinessException.cs
        ├── NotFoundException.cs
        ├── ValidationException.cs
        └── ConflictException.cs

---

## Setup

### Requirements

- .NET 10 SDK
- Visual Studio 2022 or Rider

### Run

Open solution in Visual Studio and press F5.

API will be available at:
https://localhost:{port}/scalar/v1

---

## Test Endpoints

| Endpoint | Description | Expected Status |
|---|---|---|
| GET /api/test/success | Successful response | 200 |
| GET /api/test/not-found/{id} | NotFoundException | 404 |
| GET /api/test/validation-error | ValidationException | 400 |
| GET /api/test/conflict/{id} | ConflictException | 409 |
| GET /api/test/server-error | Unhandled exception | 500 |

---

## Key Design Decisions

**Single responsibility for exception handling**
All exceptions are caught in one place. Controllers contain no try-catch blocks.

**RFC 7807 ProblemDetails**
Standard error response format. Frontend and API consumers handle one consistent structure.

**Categorized logging**
BusinessException → LogWarning (expected, domain-level)
Unhandled Exception → LogError (unexpected, system-level)

**Stack trace protection**
Unhandled exception details never reach the client. Only generic message is returned.

**Domain independence**
Domain layer has no dependency on ASP.NET Core or HTTP concepts.

---

## Important Engineering Concepts

- Middleware pipeline and execution order
- Global exception handling pattern
- RFC 7807 ProblemDetails standard
- Structured logging with categorized severity
- Domain layer isolation from HTTP concerns
- Extension methods for clean Program.cs

---

## Related Topics

- Serilog Structured Logging
- Middleware Pipeline
- Clean Architecture
- Validation (FluentValidation)
- OpenTelemetry Distributed Tracing

---

## Related Blog Article

Coming soon.

---

## Learning Outcomes

- Understanding middleware pipeline execution order
- Implementing production-grade exception handling
- Standardizing API error responses with RFC 7807
- Separating domain exceptions from HTTP concerns
- Writing clean Program.cs with extension methods