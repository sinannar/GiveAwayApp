using System.Net.Http.Json;

namespace GiveAwayApp.Web;

public sealed class GiveawayApiClient(HttpClient httpClient)
{
    private readonly HttpClient _httpClient = httpClient;

    public Task<IReadOnlyList<GiveawayEventSummaryDto>?> ListEventsAsync(CancellationToken cancellationToken = default)
        => _httpClient.GetFromJsonAsync<IReadOnlyList<GiveawayEventSummaryDto>>("/api/events", cancellationToken);

    public Task<GiveawayEventDetailDto?> GetEventAsync(Guid eventId, CancellationToken cancellationToken = default)
        => _httpClient.GetFromJsonAsync<GiveawayEventDetailDto>($"/api/events/{eventId}", cancellationToken);

    public Task<IReadOnlyList<AttendeeApplicationDto>?> GetApplicationsAsync(Guid eventId, CancellationToken cancellationToken = default)
        => _httpClient.GetFromJsonAsync<IReadOnlyList<AttendeeApplicationDto>>($"/api/events/{eventId}/applications", cancellationToken);

    public Task<IReadOnlyList<GiveawayWinnerDto>?> GetWinnersAsync(Guid eventId, CancellationToken cancellationToken = default)
        => _httpClient.GetFromJsonAsync<IReadOnlyList<GiveawayWinnerDto>>($"/api/events/{eventId}/winners", cancellationToken);

    public async Task<GiveawayEventDetailDto> CreateEventAsync(EditGiveawayEventModel model, CancellationToken cancellationToken = default)
    {
        return await SendAsync<GiveawayEventDetailDto>(HttpMethod.Post, "/api/events", model.ToCreateRequest(), cancellationToken);
    }

    public async Task<GiveawayEventDetailDto> UpdateEventAsync(Guid eventId, EditGiveawayEventModel model, CancellationToken cancellationToken = default)
    {
        return await SendAsync<GiveawayEventDetailDto>(HttpMethod.Put, $"/api/events/{eventId}", model.ToUpdateRequest(), cancellationToken);
    }

    public Task<GiveawayEventDetailDto> OpenApplicationsAsync(Guid eventId, CancellationToken cancellationToken = default)
        => SendAsync<GiveawayEventDetailDto>(HttpMethod.Post, $"/api/events/{eventId}/open", body: null, cancellationToken);

    public Task<GiveawayEventDetailDto> CloseApplicationsAsync(Guid eventId, CancellationToken cancellationToken = default)
        => SendAsync<GiveawayEventDetailDto>(HttpMethod.Post, $"/api/events/{eventId}/close", body: null, cancellationToken);

    public Task<GiveawayEventDetailDto> PublishWinnersAsync(Guid eventId, CancellationToken cancellationToken = default)
        => SendAsync<GiveawayEventDetailDto>(HttpMethod.Post, $"/api/events/{eventId}/publish", body: null, cancellationToken);

    public Task<IReadOnlyList<GiveawayWinnerDto>> RunDrawAsync(Guid eventId, CancellationToken cancellationToken = default)
        => SendAsync<IReadOnlyList<GiveawayWinnerDto>>(HttpMethod.Post, $"/api/events/{eventId}/draw", body: null, cancellationToken);

    public Task<AttendeeApplicationDto> SubmitApplicationAsync(Guid eventId, ApplyForGiveawayModel model, CancellationToken cancellationToken = default)
        => SendAsync<AttendeeApplicationDto>(HttpMethod.Post, $"/api/events/{eventId}/applications", model.ToRequest(), cancellationToken);

    private async Task<T> SendAsync<T>(HttpMethod method, string uri, object? body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, uri);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            var payload = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            return payload ?? throw new InvalidOperationException("API returned an empty response.");
        }

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetailsDto>(cancellationToken);
        throw new GiveawayApiException(problem?.Detail ?? response.ReasonPhrase ?? "Request failed.");
    }
}

public sealed class GiveawayApiException(string message) : Exception(message);

public enum GiveawayEventStateDto
{
    Draft = 0,
    Open = 1,
    Closed = 2,
    Drawn = 3,
    Published = 4
}

public sealed record GiveawayEventSummaryDto(
    Guid Id,
    string Name,
    string? Description,
    string? Location,
    string? GiftDescription,
    DateTimeOffset ScheduledAt,
    int WinnerCount,
    GiveawayEventStateDto State,
    int ApplicationCount,
    int WinnerCountSelected);

public sealed record GiveawayEventDetailDto(
    Guid Id,
    string Name,
    string? Description,
    string? Location,
    string? GiftDescription,
    DateTimeOffset ScheduledAt,
    int WinnerCount,
    GiveawayEventStateDto State,
    int ApplicationCount,
    IReadOnlyList<GiveawayWinnerDto> Winners);

public sealed record GiveawayWinnerDto(Guid ApplicationId, string DisplayName, string Email);

public sealed record AttendeeApplicationDto(Guid Id, string DisplayName, string Email, string? Note, DateTimeOffset SubmittedAt);

public sealed record EventChangedMessage(Guid EventId, string ChangeType);

public sealed record CreateGiveawayEventRequest(
    string Name,
    string? Description,
    string? Location,
    string? GiftDescription,
    DateTimeOffset ScheduledAt,
    int WinnerCount);

public sealed record UpdateGiveawayEventRequest(
    string Name,
    string? Description,
    string? Location,
    string? GiftDescription,
    DateTimeOffset ScheduledAt,
    int WinnerCount);

public sealed record SubmitApplicationRequest(string DisplayName, string Email, string? Note);

public sealed record ProblemDetailsDto(string? Title, string? Detail, int? Status);

public sealed class EditGiveawayEventModel
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string? GiftDescription { get; set; }
    public DateTimeOffset ScheduledAt { get; set; } = DateTimeOffset.UtcNow.AddDays(7);
    public int WinnerCount { get; set; } = 1;

    public static EditGiveawayEventModel FromDetail(GiveawayEventDetailDto detail)
    {
        return new EditGiveawayEventModel
        {
            Id = detail.Id,
            Name = detail.Name,
            Description = detail.Description,
            Location = detail.Location,
            GiftDescription = detail.GiftDescription,
            ScheduledAt = detail.ScheduledAt,
            WinnerCount = detail.WinnerCount
        };
    }

    public CreateGiveawayEventRequest ToCreateRequest()
        => new(Name, Description, Location, GiftDescription, ScheduledAt, WinnerCount);

    public UpdateGiveawayEventRequest ToUpdateRequest()
        => new(Name, Description, Location, GiftDescription, ScheduledAt, WinnerCount);
}

public sealed class ApplyForGiveawayModel
{
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Note { get; set; }

    public SubmitApplicationRequest ToRequest() => new(DisplayName, Email, Note);
}
