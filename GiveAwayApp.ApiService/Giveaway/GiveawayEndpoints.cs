using Microsoft.AspNetCore.Http.HttpResults;

namespace GiveAwayApp.ApiService.Giveaway;

public static class GiveawayEndpoints
{
    public static IEndpointRouteBuilder MapGiveawayEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/events");

        group.MapGet("/", (InMemoryGiveawayStore store) =>
        {
            var items = store.List().Select(item => ToSummary(item, store)).ToArray();
            return Results.Ok(items);
        });

        group.MapGet("/{eventId:guid}", Results<Ok<GiveawayEventDetailResponse>, ProblemHttpResult> (Guid eventId, InMemoryGiveawayStore store) =>
        {
            var item = store.Get(eventId);
            if (item is null)
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, detail: "The requested event was not found.");
            }

            return TypedResults.Ok(ToDetail(item, store));
        });

        group.MapGet("/{eventId:guid}/applications", Results<Ok<AttendeeApplicationResponse[]>, ProblemHttpResult> (Guid eventId, InMemoryGiveawayStore store) =>
        {
            if (store.Get(eventId) is null)
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, detail: "The requested event was not found.");
            }

            var items = store.List(eventId)
                .Select(item => new AttendeeApplicationResponse(item.Id, item.DisplayName, item.Email, item.Note, item.SubmittedAt))
                .ToArray();

            return TypedResults.Ok(items);
        });

        group.MapGet("/{eventId:guid}/winners", Results<Ok<GiveawayWinnerResponse[]>, ProblemHttpResult> (Guid eventId, InMemoryGiveawayStore store) =>
        {
            if (store.Get(eventId) is null)
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, detail: "The requested event was not found.");
            }

            var draw = store.GetDraw(eventId);
            var winners = draw?.Winners.Select(item => new GiveawayWinnerResponse(item.ApplicationId, item.DisplayName, item.Email)).ToArray() ?? [];
            return TypedResults.Ok(winners);
        });

        group.MapPost("/", async Task<IResult> (CreateGiveawayEventRequest request, InMemoryGiveawayStore store, CancellationToken cancellationToken) =>
        {
            try
            {
                var created = await store.CreateEventAsync(request, cancellationToken);
                return Results.Created($"/api/events/{created.Id}", ToDetail(created, store));
            }
            catch (GiveawayOperationException exception)
            {
                return ToProblem(exception);
            }
        });

        group.MapPut("/{eventId:guid}", async Task<IResult> (Guid eventId, UpdateGiveawayEventRequest request, InMemoryGiveawayStore store, CancellationToken cancellationToken) =>
        {
            try
            {
                var updated = await store.UpdateEventAsync(eventId, request, cancellationToken);
                return Results.Ok(ToDetail(updated, store));
            }
            catch (GiveawayOperationException exception)
            {
                return ToProblem(exception);
            }
        });

        group.MapPost("/{eventId:guid}/open", async Task<IResult> (Guid eventId, InMemoryGiveawayStore store, CancellationToken cancellationToken) =>
        {
            try
            {
                var updated = await store.OpenApplicationsAsync(eventId, cancellationToken);
                return Results.Ok(ToDetail(updated, store));
            }
            catch (GiveawayOperationException exception)
            {
                return ToProblem(exception);
            }
        });

        group.MapPost("/{eventId:guid}/close", async Task<IResult> (Guid eventId, InMemoryGiveawayStore store, CancellationToken cancellationToken) =>
        {
            try
            {
                var updated = await store.CloseApplicationsAsync(eventId, cancellationToken);
                return Results.Ok(ToDetail(updated, store));
            }
            catch (GiveawayOperationException exception)
            {
                return ToProblem(exception);
            }
        });

        group.MapPost("/{eventId:guid}/publish", async Task<IResult> (Guid eventId, InMemoryGiveawayStore store, CancellationToken cancellationToken) =>
        {
            try
            {
                var updated = await store.PublishWinnersAsync(eventId, cancellationToken);
                return Results.Ok(ToDetail(updated, store));
            }
            catch (GiveawayOperationException exception)
            {
                return ToProblem(exception);
            }
        });

        group.MapPost("/{eventId:guid}/applications", async Task<IResult> (Guid eventId, SubmitApplicationRequest request, InMemoryGiveawayStore store, CancellationToken cancellationToken) =>
        {
            try
            {
                var created = await store.SubmitApplicationAsync(eventId, request, cancellationToken);
                return Results.Ok(new AttendeeApplicationResponse(created.Id, created.DisplayName, created.Email, created.Note, created.SubmittedAt));
            }
            catch (GiveawayOperationException exception)
            {
                return ToProblem(exception);
            }
        });

        group.MapPost("/{eventId:guid}/draw", async Task<IResult> (Guid eventId, InMemoryGiveawayStore store, CancellationToken cancellationToken) =>
        {
            try
            {
                var draw = await store.RunDrawAsync(eventId, cancellationToken);
                var winners = draw.Winners.Select(item => new GiveawayWinnerResponse(item.ApplicationId, item.DisplayName, item.Email)).ToArray();
                return Results.Ok(winners);
            }
            catch (GiveawayOperationException exception)
            {
                return ToProblem(exception);
            }
        });

        return endpoints;
    }

    private static GiveawayEventSummaryResponse ToSummary(GiveawayEvent item, InMemoryGiveawayStore store)
    {
        var applicationCount = store.List(item.Id).Count;
        var winnerCountSelected = store.GetDraw(item.Id)?.Winners.Count ?? 0;

        return new GiveawayEventSummaryResponse(
            item.Id,
            item.Name,
            item.Description,
            item.Location,
            item.GiftDescription,
            item.ScheduledAt,
            item.WinnerCount,
            item.State,
            applicationCount,
            winnerCountSelected);
    }

    private static GiveawayEventDetailResponse ToDetail(GiveawayEvent item, InMemoryGiveawayStore store)
    {
        var applications = store.List(item.Id);
        var winners = store.GetDraw(item.Id)?.Winners
            .Select(winner => new GiveawayWinnerResponse(winner.ApplicationId, winner.DisplayName, winner.Email))
            .ToArray() ?? [];

        return new GiveawayEventDetailResponse(
            item.Id,
            item.Name,
            item.Description,
            item.Location,
            item.GiftDescription,
            item.ScheduledAt,
            item.WinnerCount,
            item.State,
            applications.Count,
            winners);
    }

    private static IResult ToProblem(GiveawayOperationException exception)
    {
        return Results.Problem(
            title: "Giveaway request failed",
            detail: exception.Message,
            statusCode: exception.StatusCode);
    }
}
