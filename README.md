# CreditSpring Onboarding API

A production-style customer onboarding and loan application platform built with ASP.NET Core, React, and PostgreSQL.

This project models a realistic digital lending workflow where customers can start an application, save progress, submit for review, and track their application status from start to finish.

## Features

- Start a new loan application
- Capture personal details
- Capture employment information
- Capture income and expenses
- Choose loan amount and repayment term
- Save progress across steps
- Submit an application
- Track application status
- View application timeline/history

## Core Modules

- Applicant Profile
- Loan Application
- Affordability Assessment
- Offer Generation
- Application Status Tracking
- Audit Trail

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

## Domain Model

- `Applicant`
- `Application`
- `EmploymentDetail`
- `IncomeExpenseProfile`
- `LoanOffer`
- `ApplicationStatusHistory`
- `AuditEvent`

## Business Rules

- An application cannot be submitted if required fields are missing
- Affordability checks must pass before approval
- Loan amount and term must stay within product rules
- Every status change is recorded
- Key actions are captured in the audit trail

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

## Architecture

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

## Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js
- Docker Desktop

### Run the project

1. Clone the repository
2. Start the PostgreSQL container
3. Apply database migrations
4. Run the API
5. Start the frontend

### Example environment setup

Create an `appsettings.Development.json` or use environment variables for local configuration.

Example connection settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<your-local-postgresql-connection-string>"
  }
}
```

### Common commands

```bash
dotnet build
dotnet ef database update --project src/CreditSpring.Infrastructure --startup-project src/CreditSpring.Api
dotnet run --project src/CreditSpring.Api
```

## Testing

The project is being built with:

- Unit tests for business rules and affordability logic
- Integration tests for end-to-end application flow

## Roadmap

- [x] Solution structure setup
- [x] Database container setup
- [ ] Domain model implementation
- [ ] EF Core migrations
- [ ] Application creation endpoint
- [ ] Step-based update endpoints
- [ ] Submission workflow
- [ ] Affordability engine
- [ ] Offer generation
- [ ] Status timeline
- [ ] Audit trail logging
- [ ] Unit tests
- [ ] Integration tests
- [ ] Frontend implementation
- [ ] Deployment

## Future Enhancements

- Authentication and authorization
- Admin review dashboard
- Document upload support
- Notifications
- Configurable product rules
- CI/CD pipeline

## License

This project is for educational and portfolio purposes.
