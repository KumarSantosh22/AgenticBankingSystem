
using AgenticBankingSystem.AppHost;

var builder = DistributedApplication.CreateBuilder(args);

#region Redis and Postgres
var redis = builder.AddRedis("redis")
            .WithDataVolume();

var postgresUser = builder.AddParameter(
    Constants.Parameters.PostgresUser,
    secret: false);

var postgresPassword = builder.AddParameter(
    Constants.Parameters.PostgresPassword,
    secret: true);

var postgres = builder.AddPostgres("postgres")
    .WithUserName(postgresUser)
    .WithPassword(postgresPassword)
    .WithHostPort(64064)
    .WithDataVolume();

var accountsDb = postgres.AddDatabase(Constants.Databases.AccountsDb);
var transactionsDb = postgres.AddDatabase(Constants.Databases.TransactionsDb);
var servicesDb = postgres.AddDatabase(Constants.Databases.ServicesDb);
var agentsDb = postgres.AddDatabase(Constants.Databases.AgentsDb);

#endregion


var accountsApi = builder.AddDotnetProject(Constants.Projects.ABS_Accounts_API,
    Constants.ProjectsReferencePaths.ABS_Accounts_API)
        .WithReference(accountsDb)
        .WithReference(redis)
        .WaitFor(accountsDb)
        .WaitFor(redis);

var servicesApi = builder.AddDotnetProject(Constants.Projects.ABS_Services_API,
    Constants.ProjectsReferencePaths.ABS_Services_API)
        .WithReference(servicesDb)
        .WithReference(redis)
        .WaitFor(servicesDb)
        .WaitFor(redis);

var transactionsApi = builder.AddDotnetProject(Constants.Projects.ABS_Transactions_API,
    Constants.ProjectsReferencePaths.ABS_Transactions_API)
        .WithReference(transactionsDb)
        .WithReference(redis)
        .WaitFor(transactionsDb)
        .WaitFor(redis);

var accountsMcp = builder.AddDotnetProject(
    Constants.Projects.ABS_Accounts_MCP,
    Constants.ProjectsReferencePaths.ABS_Accounts_MCP)
        .WithHttpEndpoint(name: "http")
        .WithReference(accountsApi)
        .WaitFor(accountsApi);

var transactionsMcp = builder.AddDotnetProject(
    Constants.Projects.ABS_Transactions_MCP,
    Constants.ProjectsReferencePaths.ABS_Transactions_MCP)
        .WithHttpEndpoint(name: "http")
        .WithReference(transactionsApi)
        .WaitFor(transactionsApi);

var servicesMcp = builder.AddDotnetProject(
    Constants.Projects.ABS_Services_MCP,
    Constants.ProjectsReferencePaths.ABS_Services_MCP)
        .WithHttpEndpoint(name: "http")
        .WithReference(servicesApi)
        .WaitFor(servicesApi);

builder.AddDotnetProject(Constants.Projects.ABS_Agents_API,
    Constants.ProjectsReferencePaths.ABS_Agents_API)
        .WithReference(agentsDb)
        .WithReference(redis)
        .WithReference(accountsMcp)
        .WithReference(transactionsMcp)
        .WithReference(servicesMcp)
        .WaitFor(agentsDb)
        .WaitFor(redis)
        .WaitFor(accountsMcp)
        .WaitFor(transactionsMcp)
        .WaitFor(servicesMcp);

builder.Build().Run();
