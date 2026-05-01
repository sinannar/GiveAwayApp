namespace GiveAwayApp.ApiService.Giveaway;

public enum GiveawayEventState
{
    Draft = 0,
    Open = 1,
    Closed = 2,
    Drawn = 3,
    Published = 4
}

public sealed record GiveawayEvent(
    Guid Id,
    string Name,
    string? Description,
    string? Location,
    string? GiftDescription,
    DateTimeOffset ScheduledAt,
    int WinnerCount,
    GiveawayEventState State,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record AttendeeApplication(
    Guid Id,
    Guid EventId,
    string DisplayName,
    string Email,
    string? Note,
    string UniqueKey,
    DateTimeOffset SubmittedAt);

public sealed record GiveawayWinner(
    Guid ApplicationId,
    string DisplayName,
    string Email);

public sealed record GiveawayDrawResult(
    Guid EventId,
    DateTimeOffset DrawnAt,
    IReadOnlyList<GiveawayWinner> Winners);

public interface IGiveawayEventRepository
{
    IReadOnlyList<GiveawayEvent> List();
    GiveawayEvent? Get(Guid eventId);
}

public interface IApplicationRepository
{
    IReadOnlyList<AttendeeApplication> List(Guid eventId);
    AttendeeApplication? FindByUniqueKey(Guid eventId, string uniqueKey);
}

public interface IDrawRepository
{
    GiveawayDrawResult? GetDraw(Guid eventId);
}

public sealed class GiveawayOperationException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public static class GiveawayChangeTypes
{
    public const string EventChanged = "event-changed";
    public const string ApplicationsChanged = "applications-changed";
    public const string DrawCompleted = "draw-completed";
}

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

public sealed record SubmitApplicationRequest(
    string DisplayName,
    string Email,
    string? Note);

public sealed record GiveawayWinnerResponse(
    Guid ApplicationId,
    string DisplayName,
    string Email);

public sealed record AttendeeApplicationResponse(
    Guid Id,
    string DisplayName,
    string Email,
    string? Note,
    DateTimeOffset SubmittedAt);

public sealed record GiveawayEventSummaryResponse(
    Guid Id,
    string Name,
    string? Description,
    string? Location,
    string? GiftDescription,
    DateTimeOffset ScheduledAt,
    int WinnerCount,
    GiveawayEventState State,
    int ApplicationCount,
    int WinnerCountSelected);

public sealed record GiveawayEventDetailResponse(
    Guid Id,
    string Name,
    string? Description,
    string? Location,
    string? GiftDescription,
    DateTimeOffset ScheduledAt,
    int WinnerCount,
    GiveawayEventState State,
    int ApplicationCount,
    IReadOnlyList<GiveawayWinnerResponse> Winners);
