using System.Net;

namespace GiveAwayApp.ApiService.Giveaway;

public sealed class InMemoryGiveawayStore(IGiveawayNotifier notifier) : IGiveawayEventRepository, IApplicationRepository, IDrawRepository
{
    private readonly object _sync = new();
    private readonly Dictionary<Guid, GiveawayEvent> _events = [];
    private readonly Dictionary<Guid, List<AttendeeApplication>> _applications = [];
    private readonly Dictionary<Guid, GiveawayDrawResult> _draws = [];
    private readonly IGiveawayNotifier _notifier = notifier;

    public IReadOnlyList<GiveawayEvent> List()
    {
        lock (_sync)
        {
            return _events.Values
                .OrderBy(item => item.ScheduledAt)
                .ThenBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
                .Select(Clone)
                .ToArray();
        }
    }

    public GiveawayEvent? Get(Guid eventId)
    {
        lock (_sync)
        {
            return _events.TryGetValue(eventId, out var item) ? Clone(item) : null;
        }
    }

    public IReadOnlyList<AttendeeApplication> List(Guid eventId)
    {
        lock (_sync)
        {
            return _applications.TryGetValue(eventId, out var items)
                ? items.OrderBy(item => item.SubmittedAt).Select(Clone).ToArray()
                : [];
        }
    }

    public AttendeeApplication? FindByUniqueKey(Guid eventId, string uniqueKey)
    {
        lock (_sync)
        {
            if (!_applications.TryGetValue(eventId, out var items))
            {
                return null;
            }

            var item = items.FirstOrDefault(application => application.UniqueKey == uniqueKey);
            return item is null ? null : Clone(item);
        }
    }

    public GiveawayDrawResult? GetDraw(Guid eventId)
    {
        lock (_sync)
        {
            return _draws.TryGetValue(eventId, out var draw) ? Clone(draw) : null;
        }
    }

    public async Task<GiveawayEvent> CreateEventAsync(CreateGiveawayEventRequest request, CancellationToken cancellationToken = default)
    {
        ValidateEventRequest(request.Name, request.ScheduledAt, request.WinnerCount);

        GiveawayEvent created;
        lock (_sync)
        {
            var now = DateTimeOffset.UtcNow;
            created = new GiveawayEvent(
                Guid.NewGuid(),
                request.Name.Trim(),
                Clean(request.Description),
                Clean(request.Location),
                Clean(request.GiftDescription),
                request.ScheduledAt,
                request.WinnerCount,
                GiveawayEventState.Draft,
                now,
                now);

            _events[created.Id] = created;
            _applications[created.Id] = [];
        }

        await _notifier.NotifyChangeAsync(created.Id, GiveawayChangeTypes.EventChanged, cancellationToken);
        return Clone(created);
    }

    public async Task<GiveawayEvent> UpdateEventAsync(Guid eventId, UpdateGiveawayEventRequest request, CancellationToken cancellationToken = default)
    {
        ValidateEventRequest(request.Name, request.ScheduledAt, request.WinnerCount);

        GiveawayEvent updated;
        lock (_sync)
        {
            var existing = GetRequiredEvent(eventId);
            updated = existing with
            {
                Name = request.Name.Trim(),
                Description = Clean(request.Description),
                Location = Clean(request.Location),
                GiftDescription = Clean(request.GiftDescription),
                ScheduledAt = request.ScheduledAt,
                WinnerCount = request.WinnerCount,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            _events[eventId] = updated;
        }

        await _notifier.NotifyChangeAsync(eventId, GiveawayChangeTypes.EventChanged, cancellationToken);
        return Clone(updated);
    }

    public async Task<GiveawayEvent> OpenApplicationsAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        GiveawayEvent updated;
        lock (_sync)
        {
            var existing = GetRequiredEvent(eventId);
            if (existing.State is not GiveawayEventState.Draft and not GiveawayEventState.Closed)
            {
                throw new GiveawayOperationException("Applications can only be opened from Draft or Closed state.", (int)HttpStatusCode.Conflict);
            }

            updated = existing with { State = GiveawayEventState.Open, UpdatedAt = DateTimeOffset.UtcNow };
            _events[eventId] = updated;
        }

        await _notifier.NotifyChangeAsync(eventId, GiveawayChangeTypes.EventChanged, cancellationToken);
        return Clone(updated);
    }

    public async Task<GiveawayEvent> CloseApplicationsAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        GiveawayEvent updated;
        lock (_sync)
        {
            var existing = GetRequiredEvent(eventId);
            if (existing.State != GiveawayEventState.Open)
            {
                throw new GiveawayOperationException("Applications can only be closed while the event is open.", (int)HttpStatusCode.Conflict);
            }

            updated = existing with { State = GiveawayEventState.Closed, UpdatedAt = DateTimeOffset.UtcNow };
            _events[eventId] = updated;
        }

        await _notifier.NotifyChangeAsync(eventId, GiveawayChangeTypes.EventChanged, cancellationToken);
        return Clone(updated);
    }

    public async Task<GiveawayEvent> PublishWinnersAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        GiveawayEvent updated;
        lock (_sync)
        {
            var existing = GetRequiredEvent(eventId);
            if (existing.State == GiveawayEventState.Published)
            {
                return Clone(existing);
            }

            if (existing.State != GiveawayEventState.Drawn)
            {
                throw new GiveawayOperationException("Winners can only be published after a draw completes.", (int)HttpStatusCode.Conflict);
            }

            updated = existing with { State = GiveawayEventState.Published, UpdatedAt = DateTimeOffset.UtcNow };
            _events[eventId] = updated;
        }

        await _notifier.NotifyChangeAsync(eventId, GiveawayChangeTypes.EventChanged, cancellationToken);
        return Clone(updated);
    }

    public async Task<AttendeeApplication> SubmitApplicationAsync(Guid eventId, SubmitApplicationRequest request, CancellationToken cancellationToken = default)
    {
        var displayName = Clean(request.DisplayName);
        var email = Clean(request.Email);

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new GiveawayOperationException("Display name is required.", (int)HttpStatusCode.BadRequest);
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new GiveawayOperationException("Email is required.", (int)HttpStatusCode.BadRequest);
        }

        AttendeeApplication application;
        lock (_sync)
        {
            var existing = GetRequiredEvent(eventId);
            if (existing.State != GiveawayEventState.Open)
            {
                throw new GiveawayOperationException("Applications are not open for this event.", (int)HttpStatusCode.Conflict);
            }

            var uniqueKey = NormalizeEmail(email);
            var items = _applications[eventId];
            if (items.Any(item => item.UniqueKey == uniqueKey))
            {
                throw new GiveawayOperationException("This attendee has already applied to the selected event.", (int)HttpStatusCode.Conflict);
            }

            application = new AttendeeApplication(
                Guid.NewGuid(),
                eventId,
                displayName!,
                email!,
                Clean(request.Note),
                uniqueKey,
                DateTimeOffset.UtcNow);

            items.Add(application);
            _events[eventId] = existing with { UpdatedAt = DateTimeOffset.UtcNow };
        }

        await _notifier.NotifyChangeAsync(eventId, GiveawayChangeTypes.ApplicationsChanged, cancellationToken);
        return Clone(application);
    }

    public async Task<GiveawayDrawResult> RunDrawAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        GiveawayDrawResult drawResult;
        lock (_sync)
        {
            var existing = GetRequiredEvent(eventId);
            if (existing.State == GiveawayEventState.Drawn || existing.State == GiveawayEventState.Published)
            {
                return Clone(_draws[eventId]);
            }

            if (existing.State != GiveawayEventState.Closed)
            {
                throw new GiveawayOperationException("The event must be closed before running the draw.", (int)HttpStatusCode.Conflict);
            }

            var applications = _applications[eventId];
            if (applications.Count == 0)
            {
                throw new GiveawayOperationException("At least one application is required before running the draw.", (int)HttpStatusCode.BadRequest);
            }

            var winners = applications
                .OrderBy(_ => Random.Shared.Next())
                .Take(Math.Min(existing.WinnerCount, applications.Count))
                .Select(item => new GiveawayWinner(item.Id, item.DisplayName, item.Email))
                .ToArray();

            drawResult = new GiveawayDrawResult(eventId, DateTimeOffset.UtcNow, winners);
            _draws[eventId] = drawResult;
            _events[eventId] = existing with { State = GiveawayEventState.Drawn, UpdatedAt = DateTimeOffset.UtcNow };
        }

        await _notifier.NotifyChangeAsync(eventId, GiveawayChangeTypes.DrawCompleted, cancellationToken);
        return Clone(drawResult);
    }

    private GiveawayEvent GetRequiredEvent(Guid eventId)
    {
        if (!_events.TryGetValue(eventId, out var existing))
        {
            throw new GiveawayOperationException("The requested event was not found.", (int)HttpStatusCode.NotFound);
        }

        return existing;
    }

    private static void ValidateEventRequest(string? name, DateTimeOffset scheduledAt, int winnerCount)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new GiveawayOperationException("Event name is required.", (int)HttpStatusCode.BadRequest);
        }

        if (winnerCount <= 0)
        {
            throw new GiveawayOperationException("Winner count must be greater than zero.", (int)HttpStatusCode.BadRequest);
        }

        if (scheduledAt == default)
        {
            throw new GiveawayOperationException("A scheduled date and time is required.", (int)HttpStatusCode.BadRequest);
        }
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string NormalizeEmail(string value) => value.Trim().ToUpperInvariant();

    private static GiveawayEvent Clone(GiveawayEvent item) => item with { };

    private static AttendeeApplication Clone(AttendeeApplication item) => item with { };

    private static GiveawayDrawResult Clone(GiveawayDrawResult item) => item with
    {
        Winners = item.Winners.Select(winner => winner with { }).ToArray()
    };
}
