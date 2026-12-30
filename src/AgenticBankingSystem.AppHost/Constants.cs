namespace AgenticBankingSystem.AppHost
{
    public static class Constants
    {
        public static class Databases
        {
            public const string IAMDb = "identitydb";
            public const string AccountsDb = "accountsdb";
            public const string TransactionsDb = "transactionsdb";
            public const string ServicesDb = "servicesdb";
            public const string AgentsDb = "agentsdb";
        }

        public static class Projects
        {
            public const string ABS_IAM_API = "abs-iam-api";
            public const string ABS_Accounts_API = "abs-accounts-api";
            public const string ABS_Agents_API = "abs-agents-api";
            public const string ABS_Services_API = "abs-services-api";
            public const string ABS_Transactions_API = "abs-transactions-api";
            public const string ABS_Accounts_MCP = "abs-accounts-mcp";
            public const string ABS_Transactions_MCP = "abs-transactions-mcp";
            public const string ABS_Services_MCP = "abs-services-mcp";
        }

        public static class ProjectsReferencePaths
        {
            public const string ABS_IAM_API = @"..\ABS.IAM.API\ABS.IAM.API.csproj";
            public const string ABS_Accounts_API = @"..\ABS.Accounts.API\ABS.Accounts.API.csproj";
            public const string ABS_Agents_API = @"..\ABS.Agents.API\ABS.Agents.API.csproj";
            public const string ABS_Services_API = @"..\ABS.Services.API\ABS.Services.API.csproj";
            public const string ABS_Transactions_API = @"..\ABS.Transactions.API\ABS.Transactions.API.csproj";
            public const string ABS_Accounts_MCP = @"..\McpServers\ABS.McpServers.Accounts\ABS.McpServers.Accounts.csproj";
            public const string ABS_Transactions_MCP = @"..\McpServers\ABS.McpServers.Transactions\ABS.McpServers.Transactions.csproj";
            public const string ABS_Services_MCP = @"..\McpServers\ABS.McpServers.Services\ABS.McpServers.Services.csproj";
        }

        public static class Parameters
        {
            public const string PostgresUser = "postgres-user";
            public const string PostgresPassword = "postgres-password";
        }
    }
}
