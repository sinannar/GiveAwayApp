using Microsoft.AspNetCore.SignalR.Client;

namespace GiveAwayApp.Web;

public sealed class GiveawayHubClient : IAsyncDisposable
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<GiveawayHubClient> _logger;
    private readonly SemaphoreSlim _sync = new(1, 1);
    private HubConnection? _connection;
    private readonly Dictionary<Guid, List<Func<EventChangedMessage, Task>>> _handlers = [];

    public GiveawayHubClient(IConfiguration configuration, ILogger<GiveawayHubClient> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Func<Task>> SubscribeAsync(Guid eventId, Func<EventChangedMessage, Task> handler)
    {
        await EnsureConnectedAsync();

        await _sync.WaitAsync();
        try
        {
            if (!_handlers.TryGetValue(eventId, out var handlers))
            {
                handlers = [];
                _handlers[eventId] = handlers;
                await _connection!.InvokeAsync("JoinEventGroup", eventId);
            }

            handlers.Add(handler);
        }
        finally
        {
            _sync.Release();
        }

        return async () =>
        {
            await _sync.WaitAsync();
            try
            {
                if (_handlers.TryGetValue(eventId, out var handlers))
                {
                    handlers.Remove(handler);
                    if (handlers.Count == 0)
                    {
                        _handlers.Remove(eventId);
                        if (_connection is not null)
                        {
                            await _connection.InvokeAsync("LeaveEventGroup", eventId);
                        }
                    }
                }
            }
            finally
            {
                _sync.Release();
            }
        };
    }

    private async Task EnsureConnectedAsync()
    {
        if (_connection is not null)
        {
            return;
        }

        await _sync.WaitAsync();
        try
        {
            if (_connection is not null)
            {
                return;
            }

            var hubUrl = ResolveGiveawayHubUrl();
            _connection = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect()
                .Build();

            _connection.On<EventChangedMessage>("EventChanged", async message =>
            {
                List<Func<EventChangedMessage, Task>> handlers;
                await _sync.WaitAsync();
                try
                {
                    handlers = _handlers.TryGetValue(message.EventId, out var current)
                        ? [.. current]
                        : [];
                }
                finally
                {
                    _sync.Release();
                }

                foreach (var handler in handlers)
                {
                    try
                    {
                        await handler(message);
                    }
                    catch (Exception exception)
                    {
                        _logger.LogWarning(exception, "Error handling giveaway hub event for {EventId}", message.EventId);
                    }
                }
            });

            await _connection.StartAsync();
        }
        finally
        {
            _sync.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        _sync.Dispose();
    }

    private Uri ResolveGiveawayHubUrl()
    {
        var servicesSection = _configuration.GetSection("Services").GetSection("apiservice");
        foreach (var scheme in new[] { "https", "http" })
        {
            var schemeSection = servicesSection.GetSection(scheme);
            if (!string.IsNullOrWhiteSpace(schemeSection.Value))
            {
                return new Uri(new Uri(schemeSection.Value), "/hubs/giveaway");
            }

            var candidate = schemeSection.GetChildren()
                .Select(child => child.Value)
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

            if (!string.IsNullOrWhiteSpace(candidate))
            {
                return new Uri(new Uri(candidate), "/hubs/giveaway");
            }
        }

        throw new InvalidOperationException("Could not resolve the apiservice endpoint from Aspire service discovery configuration.");
    }
}
