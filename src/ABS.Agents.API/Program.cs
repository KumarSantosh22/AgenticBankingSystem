using ABS.Agents.Infra;
using App.Core.Extentions;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddAgentsDependencies(builder.Configuration);

#region API, Versioning & Swagger
builder.Services.AddAspApiVersioning();
builder.Services.AddControllers();

builder.Services.AddSwagger(
    "v1",
    new OpenApiInfo
    {
        Title = "ABS Accounts API",
        Version = "v1",
        Description = "Account Management API"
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
