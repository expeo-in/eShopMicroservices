using Catalog.API.Grpc;
using Diagnostics;
using Grpc.Core;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Ordering.API.Configurations;
using Ordering.API.Consumers;
using Ordering.API.Data;
using Ordering.API.Extensions;
using Ordering.API.Features.Orders.Commands;
using Ordering.API.Features.Queries;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using System;

// Register the GuidSerializer globally for MongoDB Driver 3.x
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

// Register Telemetry Engine under the Ordering service identity
builder.AddCustomDiagnostics("Ordering.API");

// Add services to the container.

// Bind Configuration Options
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("DatabaseSettings"));

// Register Custom Infrastructure Context
builder.Services.AddScoped<IOrderingContext, OrderingContext>();

// Register MediatR for CQRS pattern
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCustomResiliencePipelines();

// Register the auto-generated gRPC client using the configuration address
builder.Services.AddGrpcClient<CatalogGrpc.CatalogGrpcClient>(options =>
{
    options.Address = new Uri(builder.Configuration["GrpcSettings:CatalogUrl"] ?? "http://localhost:5000");
});

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.AddConsumer<PaymentConfirmedConsumer>();
    x.AddConsumer<OrderStockAllocationFailedConsumer>();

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

        cfg.ReceiveEndpoint("ordering-payment-confirmed", e => e.ConfigureConsumer<PaymentConfirmedConsumer>(context));
        cfg.ReceiveEndpoint("ordering-stock-allocation-failed", e => e.ConfigureConsumer<OrderStockAllocationFailedConsumer>(context));

        cfg.ConfigureEndpoints(context);
    });
});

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
