using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Messages.Api;

[ApiController]
[Authorize]
[Route("api/conversations")]
public sealed class ConversationsController : ControllerBase
{
    private readonly ConversationQueryService _queries;
    private readonly MessageSendingService _sending;
    private readonly ReadMarkService _readMarks;

    public ConversationsController(
        ConversationQueryService queries, MessageSendingService sending, ReadMarkService readMarks)
    {
        _queries = queries;
        _sending = sending;
        _readMarks = readMarks;
    }

    [HttpGet]
    public async Task<ActionResult<ConversationPageResponse>> List(
        [FromQuery] ListConversationsRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var page = await _queries.ListAsync(
            userId, request.Page ?? 1, request.PageSize ?? ListConversationsRequest.DefaultPageSize, cancellationToken);

        return ConversationPageResponse.From(page);
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<UnreadCountResponse>> UnreadCount(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        return new UnreadCountResponse(await _queries.CountUnreadAsync(userId, cancellationToken));
    }

    [HttpGet("{bookingId:guid}/messages")]
    public async Task<ActionResult<MessageThreadResponse>> Messages(
        Guid bookingId, [FromQuery] ListMessagesRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var thread = await _queries.GetMessagesAsync(
            userId, bookingId, request.After, request.Before, request.Limit ?? ListMessagesRequest.DefaultLimit,
            cancellationToken);

        return MessageThreadResponse.From(thread);
    }

    [HttpPost("{bookingId:guid}/messages")]
    [ServiceFilter(typeof(SendRateLimitFilter))]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<MessageResponse>> Send(
        Guid bookingId, SendMessageRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        // ValidationActionFilter has already rejected a missing id or body.
        var message = await _sending.SendAsync(
            userId, bookingId, request.ClientMessageId.GetValueOrDefault(),
            request.Body ?? throw new InvalidOperationException("Validation let a missing body through."),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, MessageResponse.From(message));
    }

    [HttpPut("{bookingId:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkRead(
        Guid bookingId, MarkReadRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await _readMarks.MarkReadAsync(userId, bookingId, request.Sequence.GetValueOrDefault(), cancellationToken);
        return NoContent();
    }
}
