using Catalog.API.Data;
using Diagnostics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register Telemetry Engine under the Catalog service identity
builder.AddCustomDiagnostics("Catalog.API");

// Add services to the container.

// 1. Add gRPC framework services at the top section
builder.Services.AddGrpc();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 2. Configure EF Core with PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("CatalogDatabase");
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Automatically apply migrations and seed data on startup for local Docker dev
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<CatalogDbContext>();
        await context.Database.MigrateAsync();
        await CatalogDbContextSeed.SeedAsync(context, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred during database migration/seeding.");
    }
}

// 2. Map the gRPC service pipeline alongside controllers
app.MapGrpcService<Catalog.API.Services.CatalogGrpcService>();

// Fallback warning for browsers hitting the gRPC endpoint directly
app.MapGet("/protos/catalog", () => "Communication with gRPC endpoints must be made through a gRPC client.");

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
