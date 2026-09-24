using Diagnostics;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

// Register Telemetry Engine under the Payment service identity
builder.AddCustomDiagnostics("Payment.API");

// Add services to the container.

builder.Services.AddControllers();

// Configure MassTransit with RabbitMQ
builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.SetKebabCaseEndpointNameFormatter();

    busConfigurator.UsingRabbitMq((context, cfg) =>
    {
        var hostName = builder.Configuration["MessageBroker:Host"] ?? "localhost";
        var username = builder.Configuration["MessageBroker:Username"] ?? "guest";
        var password = builder.Configuration["MessageBroker:Password"] ?? "guest";

        cfg.Host(hostName, "/", h =>
        {
            h.Username(username);
            h.Password(password);
        });

        cfg.ConfigureEndpoints(context);
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
