using ABS.McpServers.Accounts.ApiClients;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ABS.McpServers.Accounts.Tools;

[McpServerToolType]
public sealed class AccountsTools
{
    private readonly IAccountsApiClient _accountsApiClient;
    private readonly ILogger<AccountsTools> _logger;

    public AccountsTools(
        IAccountsApiClient accountsApiClient,
        ILogger<AccountsTools> logger)
    {
        _accountsApiClient = accountsApiClient;
        _logger = logger;
    }

    [McpServerTool]
    [Description("Retrieves bank account information using a specific account ID.")]
    public async Task<string> GetAccountsInfoAsync(
        [Description("The unique GUID identifying the bank account.")]
        string accountId,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(accountId, out var parsedAccountId))
        {
            return "Error retrieving account information: accountId must be a valid GUID.";
        }

        _logger.LogInformation(
            "Executing GetAccountsInfoAsync for account {AccountId}",
            parsedAccountId);

        try
        {
            var result = await _accountsApiClient.GetAccountsInfoAsync(
                parsedAccountId,
                cancellationToken);

            _logger.LogInformation(
                "Successfully retrieved account information.");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to retrieve account information for {AccountId}",
                parsedAccountId);

            return $"Error retrieving account information: {ex.Message}";
        }
    }
}