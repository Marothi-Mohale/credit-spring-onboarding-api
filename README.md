# Credit Spring API

A production-style **customer onboarding and loan application platform** built with **ASP.NET Core**, **React**, and **PostgreSQL**.

This project simulates the kind of lending workflow used in modern digital credit platforms, where customers can start an application, save progress, submit for review, and track their status through the full application journey.

## Overview

The system is designed around a realistic lending use case rather than simple CRUD. It focuses on:

- customer onboarding
- loan application capture
- affordability assessment
- offer generation
- application status tracking
- audit trail logging

This makes it a strong portfolio project for demonstrating backend API design, business rule implementation, workflow management, and clean architecture in a finance-oriented domain.

---

## Core Features

A customer can:

- register or start an application
- capture personal details
- capture employment details
- capture income and expenses
- choose a loan amount and term
- save progress
- submit the application
- track application status
- view application timeline/history

---

## Main Modules

- **Applicant Profile**
- **Loan Application**
- **Affordability Assessment**
- **Offer Generation**
- **Application Status Tracking**
- **Audit Trail**

---

## Planned API Endpoints

- `POST /api/applications`
- `GET /api/applications/{id}`
- `PATCH /api/applications/{id}/personal-details`
- `PATCH /api/applications/{id}/employment`
- `PATCH /api/applications/{id}/income-expenses`
- `PATCH /api/applications/{id}/loan-request`
- `POST /api/applications/{id}/submit`
- `GET /api/applications/{id}/status`
- `GET /api/applications/{id}/timeline`

---

## Domain Model

The main entities in the system include:

- `Applicant`
- `Application`
- `EmploymentDetail`
- `IncomeExpenseProfile`
- `LoanOffer`
- `ApplicationStatusHistory`
- `AuditEvent`

---

## Business Rules

This project enforces lending-related rules such as:

- an application cannot be submitted if mandatory fields are missing
- affordability must pass before approval
- loan amount and term must stay within product rules
- every status change must be logged
- important actions must be recorded in the audit trail

---

## Tech Stack

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Swagger / OpenAPI
- FluentValidation
- xUnit

### Frontend
- React
- Vite
- Tailwind CSS

### Tooling
- Docker
- GitHub
- Postman / Swagger UI

---

## Architecture

This project follows a clean, interview-friendly layered structure:

```text
CreditSpring/
  src/
    CreditSpring.Api
    CreditSpring.Application
    CreditSpring.Contracts
    CreditSpring.Domain
    CreditSpring.Infrastructure
  tests/
    CreditSpring.UnitTests
    CreditSpring.IntegrationTests
  frontend/
    creditspring-web
```

### Project Responsibilities

- **CreditSpring.Api**  
  API endpoints, configuration, middleware, Swagger, dependency injection

- **CreditSpring.Application**  
  Use cases, DTOs, validation, business workflows, service contracts

- **CreditSpring.Domain**  
  Core entities, enums, and domain rules

- **CreditSpring.Infrastructure**  
  EF Core, PostgreSQL persistence, repository/service implementations

- **CreditSpring.Contracts**  
  Request and response contracts

- **CreditSpring.UnitTests**  
  Business rule and service-level tests

- **CreditSpring.IntegrationTests**  
  End-to-end API flow tests

---

## Why This Project Matters

This project is intentionally designed to reflect a **real lending platform workflow**.

Instead of only demonstrating basic CRUD operations, it shows the ability to model:

- customer application journeys
- lending business rules
- affordability logic
- approval workflows
- timeline and audit logging
- production-style backend structure

That makes it especially relevant for backend roles in fintech, lending, and digital financial services.

---

## Local Development

### Prerequisites

Make sure you have:

- .NET 8 SDK
- Node.js
- Docker Desktop
- Git

### Backend Setup

1. Clone the repository
2. Navigate to the project root
3. Start PostgreSQL with Docker
4. Apply EF Core migrations
5. Run the API

Example Docker command:

```bash
docker run --name creditspring-postgres -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=creditspringdb -p 5433:5432 -d postgres:16
```

### Connection String

Example `appsettings.json` configuration:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5433;Database=creditspringdb;Username=postgres;Password=postgres"
}
```

### Run the API

```bash
dotnet build
dotnet ef migrations add InitialCreate --project src/CreditSpring.Infrastructure --startup-project src/CreditSpring.Api --output-dir Persistence/Migrations
dotnet ef database update --project src/CreditSpring.Infrastructure --startup-project src/CreditSpring.Api
dotnet run --project src/CreditSpring.Api
```

---

## Testing Goals

This repository is being built with testing in mind:

- **Unit tests** for affordability rules and validation logic
- **Integration tests** for full onboarding and submission flow

---

## Roadmap

- [x] Solution structure setup
- [x] PostgreSQL container setup
- [ ] Domain model implementation
- [ ] EF Core migrations
- [ ] Create application endpoint
- [ ] Update step-by-step onboarding endpoints
- [ ] Submit application workflow
- [ ] Affordability engine
- [ ] Offer generation
- [ ] Timeline and status tracking
- [ ] Audit event logging
- [ ] Unit tests
- [ ] Integration tests
- [ ] React frontend
- [ ] Deployment

---

## Future Improvements

- JWT authentication and authorization
- admin review dashboard
- document upload support
- notification service
- configurable lending product rules
- credit score integration
- CI/CD pipeline
- cloud deployment

---

## Author

**Marothi Mohale**

Software Developer focused on building practical, production-style backend systems with C#, .NET, SQL, and modern web technologies.

---

## License

This project is for educational, portfolio, and demonstration purposes.
