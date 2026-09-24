using Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Register Telemetry Engine under the Gateway identity namespace
builder.AddCustomDiagnostics("EShop.Gateway");

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseRouting();

// 2. Map the reverse proxy infrastructure into the HTTP execution pipeline
app.MapReverseProxy();

app.Run();
