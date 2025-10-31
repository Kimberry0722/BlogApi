# Project Overview
- Clean Architecture with CQRS
- Built using VS Code
- .NET 9

## Prerequisites
- .NET 9 SDK
- VS Code extensions: C# Dev Kit
- Docker & Docker Compose

## Setup & Run
1. Start services with Docker Compose:   
   docker compose up

2. Run migrations:
  dotnet ef migrations add Initial-0 \
    --project src/Infrastructure \
    --startup-project src/Api \
    --output-dir Database/Migrations

  dotnet ef database update \
    --project src/Infrastructure \
    --startup-project src/Api
    
**Additional**

## Password Policy
- Minimum length: 8
- Uppercase letters: at least 1 (A-Z)
- Lowercase letters: at least 1 (a-z)
- Digits: at least 1 (0-9)
- Special characters: at least 1 (!@#$%^&*()_+-=[]{}|;:'",.<>?)
- No whitespace

## Error Handling
- `ExceptionHandlingMiddleware` handles exceptions globally
- Validation errors: return `statusCode`, `error`, `message`, `details`
- Unhandled exceptions: return `statusCode`, `error`, `message`

## Logging & Monitoring
- Serilog + Microsoft.Extensions.Logging
- Logs request, response, errors, auth events
- Logs in JSON format in local folder

## Database Indexing
- Users Table: unique index on Email and Username
- UserProfiles / Posts Table: foreign key on UserId
- PostTags Table: foreign keys on PostId and TagId

## API Rate Limiting
- Implemented using ASP.NET Rate Limiting Middleware
- Global per-user/IP limit: 5 requests per 10 seconds
- Extra requests are rejected; limits reset every window

## Caching (Redis)
- Cache all tags
- Invalidate cache after creating a new tag

## API Documentation
- Scalar http://localhost:5203/scalar/v1

