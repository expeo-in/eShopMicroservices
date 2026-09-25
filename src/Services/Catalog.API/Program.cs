using Catalog.API.Consumers;
using Catalog.API.Data;
using Diagnostics;
using MassTransit;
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

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.AddConsumer<PaymentConfirmedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var hostName = builder.Configuration["MessageBroker:Host"] ?? "localhost";
        var username = builder.Configuration["MessageBroker:Username"] ?? "guest";
        var password = builder.Configuration["MessageBroker:Password"] ?? "guest";

        cfg.Host(hostName, "/", h =>
        {
            h.Username(username);
            h.Password(password);
        });

        cfg.ReceiveEndpoint("catalog-payment-confirmed", e =>
        {
            e.ConfigureConsumer<PaymentConfirmedConsumer>(context);
        });

        cfg.ConfigureEndpoints(context);
    });
});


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
