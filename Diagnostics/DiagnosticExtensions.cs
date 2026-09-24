using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Formatting.Compact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Diagnostics
{
    public static class DiagnosticExtensions
    {
        public static WebApplicationBuilder AddCustomDiagnostics(this WebApplicationBuilder builder, string serviceName)
        {
            // 1. Configure Serilog for Structured JSON Logging
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ServiceName", serviceName)
                .WriteTo.Console(new CompactJsonFormatter()) // Structured JSON out for production log aggregators
                .CreateLogger();

            builder.Host.UseSerilog();

            // 2. Configure OpenTelemetry Resources
            var resourceBuilder = ResourceBuilder.CreateDefault()
                .AddService(serviceName)
                .AddTelemetrySdk();

            var otlpEndpoint = builder.Configuration["TelemetrySettings:OtlpEndpoint"] ?? "http://localhost:4317";

            builder.Services.AddOpenTelemetry()
                .WithTracing(tracing =>
                {
                    tracing
                        .SetResourceBuilder(resourceBuilder)
                        .AddAspNetCoreInstrumentation(options =>
                        {
                            options.RecordException = true;
                        })
                        .AddHttpClientInstrumentation()
                        // Track MassTransit & gRPC internal Activity sources automatically
                        .AddSource("MassTransit")
                        .AddSource("eShop.Ordering.API.Resilience")
                        .AddOtlpExporter(options =>
                        {
                            options.Endpoint = new Uri(otlpEndpoint);
                        });
                });

            return builder;
        }
    }
}
