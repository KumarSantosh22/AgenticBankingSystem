using ABS.Accounts.MCP;
using ABS.McpServers.Accounts.Tools;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Aspire service defaults, if referenced by this project.
builder.AddServiceDefaults();

// Register Accounts API client.
builder.Services.AddAccountsMcpDependencies();

// Register authentication using your existing ABS JWT configuration.
// For example, reuse your shared authentication extension.
//builder.Services.AddAuthorization();

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.SessionMode = HttpServerSessionMode.Stateless;
    })
    //.AddAuthorizationFilters()
    .WithTools<AccountsTools>();

var app = builder.Build();

//app.UseAuthentication();
//app.UseAuthorization();

app.MapDefaultEndpoints();

// Protect the MCP endpoint.
app.MapMcp("/mcp");
    //.RequireAuthorization();

app.Run();

public partial class Program;