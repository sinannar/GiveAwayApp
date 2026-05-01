using GiveAwayApp.ApiService.Giveaway;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();
builder.Services.AddSignalR();

builder.Services.AddSingleton<IGiveawayNotifier, SignalRGiveawayNotifier>();
builder.Services.AddSingleton<InMemoryGiveawayStore>();
builder.Services.AddSingleton<IGiveawayEventRepository>(sp => sp.GetRequiredService<InMemoryGiveawayStore>());
builder.Services.AddSingleton<IApplicationRepository>(sp => sp.GetRequiredService<InMemoryGiveawayStore>());
builder.Services.AddSingleton<IDrawRepository>(sp => sp.GetRequiredService<InMemoryGiveawayStore>());

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Ok(new
{
    service = "GiveAwayApp.ApiService",
    message = "Giveaway API is running.",
    endpoints = new[]
    {
        "/api/events",
        "/hubs/giveaway",
        "/health"
    }
}));

app.MapGiveawayEndpoints();
app.MapHub<GiveawayHub>("/hubs/giveaway");

app.MapDefaultEndpoints();

app.Run();
