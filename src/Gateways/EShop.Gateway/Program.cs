var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseRouting();

// 2. Map the reverse proxy infrastructure into the HTTP execution pipeline
app.MapReverseProxy();

app.Run();
