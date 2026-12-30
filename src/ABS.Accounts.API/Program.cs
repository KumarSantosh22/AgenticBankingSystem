using ABS.Accounts.Infra;
using App.Core.Extentions;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

#region Aspire & Configuration
builder.AddServiceDefaults();

var connectionString =
    builder.Configuration.GetConnectionString("accountsdb")
    ?? throw new InvalidOperationException(
        "Accounts database connection string was not configured.");
#endregion

#region Database & Caching
builder.AddNpgsqlDataSource("accountsdb");
builder.AddRedisDistributedCache("redis");

builder.Services.AddAccountsInfra(connectionString);
builder.EnrichNpgsqlDbContext<AccountsDbContext>();
#endregion


#region API, Versioning & Swagger
builder.Services.AddAspApiVersioning();
builder.Services.AddControllers();

builder.Services.AddSwagger(
    "v1",
    new OpenApiInfo
    {
        Title = "ABS Accounts API",
        Version = "v1",
        Description = "API for managing banking accounts"
    },
    null);
#endregion

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
