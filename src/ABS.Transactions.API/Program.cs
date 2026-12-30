using App.Core.Extentions;
using ABS.Transactions.Infra;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var connectionString =
    builder.Configuration.GetConnectionString("transactionsdb")
    ?? throw new InvalidOperationException(
        "Transactions database connection string was not configured.");

builder.AddNpgsqlDataSource("transactionsdb");
builder.AddRedisDistributedCache("redis");
builder.Services.AddTransactionsInfra(connectionString);
builder.EnrichNpgsqlDbContext<TransactionDbContext>();

builder.Services.AddAspApiVersioning();
builder.Services.AddControllers();
builder.Services.AddSwagger(
    "v1",
    new OpenApiInfo
    {
        Title = "ABS Transactions API",
        Version = "v1",
        Description = "Transactions API for ABS"
    },
    null);

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
