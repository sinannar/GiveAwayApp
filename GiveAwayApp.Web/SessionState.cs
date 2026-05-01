using System.Text.Json;
using Microsoft.JSInterop;

namespace GiveAwayApp.Web;

public sealed record AttendeeProfile(string DisplayName, string Email);

public sealed record PortalSessionState(AttendeeProfile? Attendee, IReadOnlyList<Guid> JoinedEventIds, bool AdminAuthenticated)
{
    public static PortalSessionState Empty { get; } = new(null, [], false);
}

public interface ISessionStateStore
{
    Task<PortalSessionState> GetAsync();
    Task SetAttendeeAsync(AttendeeProfile attendee);
    Task AddJoinedEventAsync(Guid eventId);
    Task SetAdminAuthenticatedAsync(bool authenticated);
    Task LogoutAttendeeAsync();
    Task LogoutAdminAsync();
}

public sealed class BrowserSessionStateStore(IJSRuntime jsRuntime) : ISessionStateStore
{
    private const string StorageKey = "giveaway.portal.session";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IJSRuntime _jsRuntime = jsRuntime;

    public async Task<PortalSessionState> GetAsync()
    {
        try
        {
            var json = await _jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", StorageKey);
            return string.IsNullOrWhiteSpace(json)
                ? PortalSessionState.Empty
                : JsonSerializer.Deserialize<PortalSessionState>(json, JsonOptions) ?? PortalSessionState.Empty;
        }
        catch (InvalidOperationException)
        {
            return PortalSessionState.Empty;
        }
    }

    public async Task SetAttendeeAsync(AttendeeProfile attendee)
    {
        var current = await GetAsync();
        await SaveAsync(current with { Attendee = attendee });
    }

    public async Task AddJoinedEventAsync(Guid eventId)
    {
        var current = await GetAsync();
        var joined = current.JoinedEventIds.Contains(eventId)
            ? current.JoinedEventIds
            : current.JoinedEventIds.Concat([eventId]).ToArray();
        await SaveAsync(current with { JoinedEventIds = joined });
    }

    public async Task SetAdminAuthenticatedAsync(bool authenticated)
    {
        var current = await GetAsync();
        await SaveAsync(current with { AdminAuthenticated = authenticated });
    }

    public async Task LogoutAttendeeAsync()
    {
        var current = await GetAsync();
        await SaveAsync(current with { Attendee = null, JoinedEventIds = [] });
    }

    public async Task LogoutAdminAsync()
    {
        var current = await GetAsync();
        await SaveAsync(current with { AdminAuthenticated = false });
    }

    private async Task SaveAsync(PortalSessionState state)
    {
        var json = JsonSerializer.Serialize(state, JsonOptions);
        try
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", StorageKey, json);
        }
        catch (InvalidOperationException)
        {
            // Ignore prerender-time storage access; the state will be saved once interactive.
        }
    }
}

public sealed class AdminOptions
{
    public const string SectionName = "Admin";
    public string Password { get; set; } = "4dm!n";
}
