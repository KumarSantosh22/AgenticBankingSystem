using ABS.Services.Infra;
using App.Core.Extentions;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var connectionString =
    builder.Configuration.GetConnectionString("servicesdb")
    ?? throw new InvalidOperationException(
        "Services database connection string was not configured.");

builder.AddNpgsqlDataSource("servicesdb");
builder.AddRedisDistributedCache("redis");
builder.Services.AddServicesInfra(connectionString);
builder.EnrichNpgsqlDbContext<ServicesDbContext>();

builder.Services.AddAspApiVersioning();
builder.Services.AddControllers();
builder.Services.AddSwagger(
    "v1",
    new OpenApiInfo
    {
        Title = "ABS Services API",
        Version = "v1",
        Description = "Banking services catalog API for ABS"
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
