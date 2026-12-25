using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Application.FreeTimes;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Bookings.Api;

[ApiController]
[Authorize]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly FreeTimeService _freeTimes;
    private readonly BookingCreationService _creation;
    private readonly BookingQueryService _queries;
    private readonly BookingActionService _actions;

    public BookingsController(
        FreeTimeService freeTimes,
        BookingCreationService creation,
        BookingQueryService queries,
        BookingActionService actions)
    {
        _freeTimes = freeTimes;
        _creation = creation;
        _queries = queries;
        _actions = actions;
    }

    [HttpGet("free-times")]
    public async Task<ActionResult<FreeTimesResponse>> FreeTimes(
        [FromQuery] FreeTimesRequest request, CancellationToken cancellationToken)
    {
        // ValidationActionFilter has already rejected a missing value.
        var schedule = await _freeTimes.GetAsync(
            request.SpecialistId.GetValueOrDefault(), request.From.GetValueOrDefault(), request.Days.GetValueOrDefault(),
            cancellationToken);

        return FreeTimesResponse.From(schedule);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<BookingResponse>> Create(
        CreateBookingRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var booking = await _creation.CreateAsync(
            userId,
            new CreateBookingCommand(
                request.SpecialistId.GetValueOrDefault(), request.ServiceId.GetValueOrDefault(),
                request.StartsAt.GetValueOrDefault(), request.Note),
            cancellationToken);

        return CreatedAtAction(nameof(Get), new { id = booking.Id }, BookingResponse.From(booking));
    }

    [HttpGet]
    public async Task<ActionResult<BookingPageResponse>> List(
        [FromQuery] ListBookingsRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var page = await _queries.ListAsync(
            userId,
            EnumWireFormat.TryParse<BookingRole>(request.As, out var role) ? role : default,
            EnumWireFormat.TryParse<BookingGroup>(request.Group, out var group) ? group : default,
            request.Page ?? 1,
            request.PageSize ?? ListBookingsRequest.DefaultPageSize,
            cancellationToken);

        return BookingPageResponse.From(page);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookingResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        return BookingResponse.From(await _queries.GetAsync(userId, id, cancellationToken));
    }

    [HttpPost("{id:guid}/accept")]
    public async Task<ActionResult<BookingResponse>> Accept(
        Guid id, AcceptBookingRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var booking = await _actions.AcceptAsync(
            userId, id, request.DurationMinutes.GetValueOrDefault(), request.Price.GetValueOrDefault(), cancellationToken);

        return BookingResponse.From(booking);
    }

    [HttpPost("{id:guid}/decline")]
    public async Task<ActionResult<BookingResponse>> Decline(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        return BookingResponse.From(await _actions.DeclineAsync(userId, id, cancellationToken));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<BookingResponse>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        return BookingResponse.From(await _actions.CancelAsync(userId, id, cancellationToken));
    }

    [HttpPost("{id:guid}/start")]
    public async Task<ActionResult<BookingResponse>> Start(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        return BookingResponse.From(await _actions.StartAsync(userId, id, cancellationToken));
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<ActionResult<BookingResponse>> Complete(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        return BookingResponse.From(await _actions.CompleteAsync(userId, id, cancellationToken));
    }
}
