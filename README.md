AgenticBankingSystem/
│
├── AgenticBankingSystem.sln
│
├── src/
│   │
│   ├── AppHost/
│   │   └── AgenticBankingSystem.AppHost/
│   │       ├── AppHost.cs
│   │       └── appsettings.json
│   │
│   ├── ServiceDefaults/
│   │   └── AgenticBankingSystem.ServiceDefaults/
│   │       └── Extensions.cs
│   │
│   ├── Api/
│   │   └── AgenticBankingSystem.Api/
│   │       ├── Controllers/
│   │       ├── Middleware/
│   │       ├── Extensions/
│   │       ├── Filters/
│   │       ├── Configuration/
│   │       └── Program.cs
│   │
│   ├── BuildingBlocks/
│   │   ├── AgenticBanking.BuildingBlocks.Domain/
│   │   ├── AgenticBanking.BuildingBlocks.Application/
│   │   ├── AgenticBanking.BuildingBlocks.Infrastructure/
│   │   └── AgenticBanking.BuildingBlocks.Contracts/
│   │
│   ├── Modules/
│   │   │
│   │   ├── Accounts/
│   │   │   ├── AgenticBanking.Accounts.Domain/
│   │   │   ├── AgenticBanking.Accounts.Application/
│   │   │   ├── AgenticBanking.Accounts.Infrastructure/
│   │   │   └── AgenticBanking.Accounts.Contracts/
│   │   │
│   │   ├── Transactions/
│   │   │   ├── AgenticBanking.Transactions.Domain/
│   │   │   ├── AgenticBanking.Transactions.Application/
│   │   │   ├── AgenticBanking.Transactions.Infrastructure/
│   │   │   └── AgenticBanking.Transactions.Contracts/
│   │   │
│   │   ├── BankingServices/
│   │   │   ├── AgenticBanking.BankingServices.Domain/
│   │   │   ├── AgenticBanking.BankingServices.Application/
│   │   │   ├── AgenticBanking.BankingServices.Infrastructure/
│   │   │   └── AgenticBanking.BankingServices.Contracts/
│   │   │
│   │   └── Identity/
│   │       ├── AgenticBanking.Identity.Domain/
│   │       ├── AgenticBanking.Identity.Application/
│   │       ├── AgenticBanking.Identity.Infrastructure/
│   │       └── AgenticBanking.Identity.Contracts/
│   │
│   ├── Agents/
│   │   ├── AgenticBanking.Agents.Abstractions/
│   │   ├── AgenticBanking.Agents.Orchestration/
│   │   ├── AgenticBanking.Agents.Accounts/
│   │   ├── AgenticBanking.Agents.Transactions/
│   │   ├── AgenticBanking.Agents.Services/
│   │   └── AgenticBanking.Agents.Infrastructure/
│   │
│   ├── MCP/
│   │   ├── AgenticBanking.MCP.Accounts/
│   │   ├── AgenticBanking.MCP.Transactions/
│   │   └── AgenticBanking.MCP.Services/
│   │
│   └── Workers/
│       └── AgenticBanking.Workers/
│
├── tests/
│   ├── UnitTests/
│   ├── IntegrationTests/
│   ├── ArchitectureTests/
│   ├── AgentEvaluationTests/
│   └── FunctionalTests/
│
├── deployment/
│   ├── docker/
│   ├── kubernetes/
│   └── terraform/
│
├── docs/
│   ├── architecture/
│   ├── adr/
│   └── diagrams/
│
└── README.md