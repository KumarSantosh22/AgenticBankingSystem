# Agentic Banking System (ABS)

An AI-powered banking application built using **.NET 10, .NET Aspire, Microservices, Model Context Protocol (MCP), and Google Gemini**.

ABS uses AI agents to interact with banking services through MCP tools. The architecture separates business capabilities, AI orchestration, and external service integrations to support modularity, scalability, and maintainability.

## Overview

The Agentic Banking System combines traditional banking microservices with AI-powered agents.

Users can interact with banking capabilities through natural language. The AI agent interprets requests, identifies the required tools, invokes the appropriate MCP server, and retrieves information from the underlying banking APIs.

### Key Features

- AI-powered conversational banking.
- Google Gemini integration using `Microsoft.Extensions.AI`.
- MCP-based tool integration.
- Independent banking microservices.
- HTTP-based service-to-service communication.
- .NET Aspire application orchestration.
- Dependency injection and layered architecture.
- PostgreSQL-ready data architecture.
- Extensible architecture for additional banking services and AI agents.

## Technology Stack

| Category | Technology |
|---|---|
| Framework | .NET 10 |
| Application Architecture | Microservices |
| Orchestration | .NET Aspire |
| API | ASP .NET Core Web API |
| AI Provider | Google Gemini |
| AI Abstraction | Microsoft.Extensions.AI |
| Agent Integration | Model Context Protocol (MCP) |
| MCP Transport | Streamable HTTP |
| Database | PostgreSQL |
| Service Communication | HTTP / Aspire Service Discovery |
| Dependency Injection | Microsoft.Extensions.DependencyInjection |
| Logging | Microsoft.Extensions.Logging |

## Solution Architecture

The solution follows a layered microservices architecture.

### High-Level Architecture

```mermaid
flowchart TD
    User["User"]
    AgentsAPI["ABS.Agents.API"]
    Coordinator["CoordinatorAgent"]
    Gemini["Google Gemini"]
    AccountsAgent["AccountsAgent"]
    TransactionsAgent["TransactionsAgent"]
    ServicesAgent["ServicesAgent"]
    AccountsMCP["Accounts MCP"]
    TransactionsMCP["Transactions MCP"]
    ServicesMCP["Services MCP"]

    User --> AgentsAPI
    AgentsAPI --> Coordinator
    Coordinator <--> Gemini
    Coordinator --> AccountsAgent
    Coordinator --> TransactionsAgent
    Coordinator --> ServicesAgent
    AccountsAgent --> AccountsMCP
    TransactionsAgent --> TransactionsMCP
    ServicesAgent --> ServicesMCP
```

### Request Flow

1. The user sends a natural-language request to `ABS.Agents.API`.
2. The chat facade passes the request to `CoordinatorAgent`.
3. The coordinator uses Google Gemini to select the relevant specialist agent or agents.
4. Each specialist uses only its own domain's MCP tools and returns its findings.
5. The coordinator combines the specialist results into a response.
6. The API returns the response to the user.

## Project Structure

```text
AgenticBankingSystem/
├── db/
│   └── ABS.DB/
├── deployments/
│   ├── docker/
│   ├── kubernetes/
│   └── terraform/
├── docs/
│   ├── adr/
│   ├── architecture/
│   └── diagrams/
├── src/
│   ├── ABS.Accounts.API/
│   ├── ABS.Accounts.Application/
│   ├── ABS.Accounts.Domain/
│   ├── ABS.Accounts.Infra/
│   ├── ABS.Agents.API/
│   ├── ABS.Agents.Application/
│   ├── ABS.Agents.Domain/
│   ├── ABS.Agents.Infra/
│   ├── ABS.Core/   
│   ├── ABS.Services.API/
│   ├── ABS.Services.Application/
│   ├── ABS.Services.Domain/
│   ├── ABS.Services.Infra/
│   ├── McpServers/
│   │   └── ABS.McpServers.Accounts/
│   ├── AgenticBankingSystem.AppHost/
│   └── AgenticBankingSystem.ServiceDefaults/
├── LICENSE
└── README.md
```

*The structure above represents the current architectural organization and can be extended as additional services are introduced.*

## Architecture Responsibilities

### ABS.Agents.API

Responsible for:
- Exposing AI agent endpoints.
- Accepting user prompts.
- Handling HTTP requests and responses.
- Delegating requests to application services.

### ABS.Agents.Application

Responsible for:
- Agent-related abstractions.
- Application interfaces.
- Request and response models.
- Application-level contracts.

### ABS.Agents.Infra

Responsible for:
- Google Gemini integration.
- `IChatClient` configuration.
- AI agent implementations.
- MCP client connections.
- Automatic function invocation.
- Facade implementations.

### ABS.McpServers.Accounts

Responsible for:
- Exposing Accounts capabilities as MCP tools.
- Managing MCP HTTP transport.
- Calling Accounts APIs through HTTP clients.
- Providing tool descriptions and parameters to AI agents.

### ABS.Accounts.API

Responsible for:
- Exposing banking account endpoints.
- Handling account-related HTTP requests.
- Enforcing business authorization.
- Returning account information.

### ABS.Accounts.Application

Responsible for:
- Account application use cases.
- Application interfaces.
- DTOs and service contracts.

### ABS.Accounts.Domain

Responsible for:
- Core banking domain entities.
- Value objects.
- Domain rules.
- Domain interfaces.

### ABS.Accounts.Infra

Responsible for:
- Database access.
- Repository implementations.
- Persistence configuration.
- External infrastructure integrations.

### AgenticBankingSystem.AppHost

Responsible for:
- Orchestrating microservices.
- Configuring service discovery.
- Defining service dependencies.
- Managing application resources during development.

## Prerequisites

Install the following tools:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Visual Studio 2026](https://visualstudio.microsoft.com/) or a compatible IDE
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (if using containerized dependencies)
- [PostgreSQL](https://www.postgresql.org/download/)
- Google Gemini API key from [Google AI Studio](https://aistudio.google.com/)

Verify your .NET installation:

```powershell
dotnet --version
```

## Configuration

### 1. Configure Gemini

Navigate to the `ABS.Agents.API` project directory.

Initialize user secrets:

```powershell
dotnet user-secrets init
```

Configure the Gemini API key:

```powershell
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

Configure the model in `appsettings.json`:

```json
{
  "Gemini": {
    "Model": "gemini-3.5-flash-lite"
  }
}
```

The model name is configurable. Use a currently available Gemini model that supports `generateContent` and function calling.

### 2. Configure Accounts MCP

Configure the MCP server URL:

```json
{
  "AccountsMcp": {
    "BaseUrl": "http://abs-accounts-mcp"
  }
}
```

The logical hostname should match the resource name registered in the Aspire AppHost.

### 3. Configure Database

Configure the PostgreSQL connection string using the appropriate application configuration or user secrets.

Example:

```json
{
  "ConnectionStrings": {
    "AccountsDb": "Host=localhost;Port=5432;Database=ABS_Accounts;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Do not commit API keys, database passwords, or other secrets to source control. Configure the database utility's base connection string in the `ABS_DB_CONNECTION_STRING` environment variable. The utility replaces its database name with each configured database name as it iterates.

```powershell
$env:ABS_DB_CONNECTION_STRING = "Host=localhost;Port=64064;Username=postgres;Password=<your-password>;Database=accountsdb"
dotnet run --project db/ABS.DB
```

The database utility iterates the configured database list and applies all actions (schema scripts and seeds) to each database by default:

Use `--action scripts` or `--action seeds` to run only one action; `--action all` explicitly runs both. The utility updates the connection string's database name for each configured database. Database names and their filename prefixes are maintained in `DatabaseConstants`; add SQL files using the pattern `{prefix}_0001_{file_name}.sql` (for example, `accounts_0001_init_accounts.sql` for `accountsdb`), incrementing the number for each additional file. Each database records completed files in its `public.database_script_history` table, so successfully applied files are skipped on subsequent runs.

### Services API

The version 1 service catalog is available at `/api/v1/services` and supports:

- `GET /api/v1/services` and `GET /api/v1/services/{id}`
- `POST /api/v1/services`
- `PUT /api/v1/services/{id}` (the route ID must match the request ID)
- `DELETE /api/v1/services/{id}`

Service requests include `name`, `category`, `monthlyFee`, `currency`, and `isActive`; `description` is optional. The service schema and sample catalog entries are initialized by the database utility for `servicesdb`.

### Transactions API

The version 1 API is available at `/api/v1/transactions` and supports:

- `GET /api/v1/transactions` and `GET /api/v1/transactions/{id}`
- `POST /api/v1/transactions`
- `PUT /api/v1/transactions/{id}` (the route ID must match the request ID)
- `DELETE /api/v1/transactions/{id}`

Transaction requests include `accountId`, `amount`, `currency`, `transactionType`, `status`, and `transactionDate`; `description` is optional.

## Running the Application

### Option 1: Visual Studio

1. Open `AgenticBankingSystem.sln`.
2. Set `AgenticBankingSystem.AppHost` as the startup project.
3. Verify your configuration and secrets.
4. Run the application.
5. Open the Aspire dashboard to monitor the services.

### Option 2: .NET CLI

Navigate to the AppHost project:

```powershell
cd src/AgenticBankingSystem.AppHost
```

Restore dependencies:

```powershell
dotnet restore
```

Run the application:

```powershell
dotnet run
```

Aspire will orchestrate the configured services and expose the dashboard.

## MCP Integration

The Accounts, Transactions, and Services MCP servers expose their APIs as read-only tools to AI agents. Each server uses the stateless Streamable HTTP transport at `/mcp`, calls its corresponding API through service discovery, and is registered with the Aspire AppHost.

Available tools include:

| MCP server | Tools |
|---|---|
| Accounts | `get_accounts_info(accountId)` |
| Transactions | `get_transactions()`, `get_transaction_info(transactionId)` |
| Services | `get_services()`, `get_service_info(serviceId)` |

`CoordinatorAgent` delegates account, transaction, and service questions to `AccountsAgent`, `TransactionsAgent`, and `ServicesAgent`, respectively. Each specialist receives only its own MCP tools. For questions spanning multiple domains, the coordinator can call multiple specialists and combine their results. The MCP tools are read-only and call their respective versioned APIs.

## Adding New Banking Capabilities

The architecture is designed to support additional microservices and MCP servers.

Potential future services:

| Service | Responsibility |
|---|---|
| Accounts | Bank account management |
| Transactions | Financial transactions |
| Customers | Customer information |
| Payments | Payment processing |
| Cards | Debit and credit card management |
| Notifications | Customer notifications |
| Loans | Loan management |

Each service can expose its capabilities through a dedicated MCP server or an appropriately organized MCP tool collection.

## Security Considerations

Security is especially important for banking applications.

- Authenticate users before accessing banking capabilities.
- Enforce account ownership and tenant authorization in the banking APIs.
- Never trust account IDs supplied by an AI model as proof of authorization.
- Keep API keys and credentials in secure configuration stores.
- Use HTTPS for externally exposed endpoints.
- Avoid logging sensitive banking information.
- Apply idempotency controls to financial operations.
- Validate all AI-generated tool arguments.
- Require appropriate confirmation and authorization for sensitive transactions.

**Important:** AI agents must never independently bypass the banking service's authentication, authorization, validation, or transaction controls.

## Development Guidelines

- Keep domain logic independent of infrastructure.
- Keep application contracts independent of external providers.
- Place Gemini and MCP integrations in the Infra layer.
- Use dependency injection instead of manually creating service instances.
- Use `IHttpClientFactory` for HTTP communication.
- Prefer Aspire service discovery over hardcoded internal service URLs.
- Keep microservices independently deployable.
- Use cancellation tokens for asynchronous operations.
- Use structured logging and avoid sensitive data.
- Maintain clear API contracts between services.

## Future Roadmap

- [ ] Complete Accounts microservice.
- [x] Complete Transactions microservice.
- [ ] Implement customer management.
- [ ] Implement reusable MCP client infrastructure.
- [ ] Introduce additional MCP servers.
- [ ] Support multiple AI agents.
- [ ] Implement authentication and authorization across services.
- [ ] Add conversation history and contextual memory.
- [ ] Introduce Redis caching.
- [ ] Implement event-driven communication.
- [ ] Add observability and distributed tracing.
- [ ] Add automated integration and end-to-end tests.
- [ ] Implement production deployment and CI/CD pipelines.

## License

Copyright 2026 ABS Contributors

Licensed under the Apache License, Version 2.0.
You may obtain a copy of the License at:

http://www.apache.org/licenses/LICENSE-2.0


**Agentic Banking System (ABS)**

*Building intelligent banking experiences through AI agents, microservices, and MCP.*