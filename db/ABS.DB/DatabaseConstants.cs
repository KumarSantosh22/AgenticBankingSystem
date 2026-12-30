internal sealed record DatabaseConfiguration(string Name, string FilePrefix);

internal static class DatabaseConstants
{
    public const string Accounts = "accountsdb";
    public const string Transactions = "transactionsdb";
    public const string Services = "servicesdb";
    public const string Agents = "agentsdb";

    public static readonly IReadOnlyList<DatabaseConfiguration> Databases =
    [
        new(Accounts, "accounts"),
        new(Transactions, "transactions"),
        new(Services, "services"),
        new(Agents, "agents")
    ];
}

enum DatabaseAction
{
    Scripts,
    Seeds,
    All
}
