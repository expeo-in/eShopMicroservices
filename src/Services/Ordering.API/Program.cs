using Catalog.API.Grpc;
using Diagnostics;
using Grpc.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Ordering.API.Configurations;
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
