using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.Messages.Domain.Entities;

namespace WorkHarbor.Messages.Application.Tests;

public class MessageSendingServiceTests
{
    private readonly ConversationFixture _f = new();
    private readonly Guid _clientMessageId = Guid.CreateVersion7();

    private Task<MessageView> Send(Guid userId, string body = "hello") =>
        _f.Sending.SendAsync(userId, _f.BookingId, _clientMessageId, body, CancellationToken.None);

    private MessageEntity Stored(ConversationEntity conversation) =>
        conversation.Append(_f.ClientId, _clientMessageId, "first", ConversationFixture.Now);

    [Fact]
    public async Task SendAsync_NewMessage_IsNumberedUnderTheLockAndSaved()
    {
        var conversation = _f.Conversation();

        var view = await Send(_f.ClientId);

        Assert.Equal((1L, "hello", true), (view.Sequence, view.Body, view.IsMine));
        Assert.Equal(1, conversation.ClientReadSequence);
        _f.Repository.Received(1).Add(Arg.Any<MessageEntity>());
        Received.InOrder(async () =>
        {
            await _f.Repository.CreateIfMissingAsync(Arg.Any<ConversationEntity>(), Arg.Any<CancellationToken>());
            await _f.Repository.LockAsync(_f.BookingId, Arg.Any<CancellationToken>());
            await _f.UnitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task SendAsync_RepeatedId_ReturnsTheFirstMessageWithoutWriting()
    {
        var conversation = _f.Conversation();
        var first = Stored(conversation);
        _f.Repository.FindSentAsync(conversation.Id, _f.ClientId, _clientMessageId, Arg.Any<CancellationToken>()).Returns(first);

        var view = await Send(_f.ClientId, "changed");

        Assert.Equal((first.Id, "first"), (view.Id, view.Body));
        _f.Repository.DidNotReceive().Add(Arg.Any<MessageEntity>());
        await _f.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_ParallelRetryStoredItWhileWaitingForTheLock_ReturnsIt()
    {
        var conversation = _f.Conversation();
        var first = Stored(conversation);
        _f.Repository.FindSentAsync(conversation.Id, _f.ClientId, _clientMessageId, Arg.Any<CancellationToken>())
            .Returns((MessageEntity?)null, first);

        var view = await Send(_f.ClientId);

        Assert.Equal(first.Id, view.Id);
        _f.Repository.DidNotReceive().Add(Arg.Any<MessageEntity>());
    }

    [Fact]
    public async Task SendAsync_ClosedBooking_IsRefused()
    {
        _f.Booking(canSend: false);

        await Assert.ThrowsAsync<MessagingClosedException>(() => Send(_f.ClientId));
        _f.Repository.DidNotReceive().Add(Arg.Any<MessageEntity>());
    }

    [Fact]
    public async Task SendAsync_RetryAfterTheBookingClosed_StillReturnsTheMessage()
    {
        var conversation = _f.Conversation();
        var first = Stored(conversation);
        _f.Repository.FindSentAsync(conversation.Id, _f.ClientId, _clientMessageId, Arg.Any<CancellationToken>()).Returns(first);
        _f.Booking(canSend: false);

        Assert.Equal(first.Id, (await Send(_f.ClientId)).Id);
    }

    [Fact]
    public async Task SendAsync_Stranger_SeesNoConversation()
    {
        await Assert.ThrowsAsync<ConversationNotFoundException>(() => Send(Guid.CreateVersion7()));
    }
}
