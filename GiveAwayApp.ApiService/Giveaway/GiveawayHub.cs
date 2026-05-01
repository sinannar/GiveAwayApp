using Microsoft.AspNetCore.SignalR;

namespace GiveAwayApp.ApiService.Giveaway;

public interface IGiveawayNotifier
{
    Task NotifyChangeAsync(Guid eventId, string changeType, CancellationToken cancellationToken = default);
}

public sealed class GiveawayHub : Hub
{
    public Task JoinEventGroup(Guid eventId) => Groups.AddToGroupAsync(Context.ConnectionId, GiveawayHubGroups.ForEvent(eventId));

    public Task LeaveEventGroup(Guid eventId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, GiveawayHubGroups.ForEvent(eventId));
}

public sealed class SignalRGiveawayNotifier(IHubContext<GiveawayHub> hubContext) : IGiveawayNotifier
{
    private readonly IHubContext<GiveawayHub> _hubContext = hubContext;

    public Task NotifyChangeAsync(Guid eventId, string changeType, CancellationToken cancellationToken = default)
    {
        return _hubContext.Clients
            .Group(GiveawayHubGroups.ForEvent(eventId))
            .SendAsync("EventChanged", new EventChangedMessage(eventId, changeType), cancellationToken);
    }
}

public static class GiveawayHubGroups
{
    public static string ForEvent(Guid eventId) => $"event:{eventId:N}";
}
