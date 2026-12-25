using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.Messages.Domain.Entities;

namespace WorkHarbor.Messages.Application.Tests;

public class ConversationReadingTests
{
    private readonly ConversationFixture _f = new();

    private MessageEntity Append(ConversationEntity conversation, Guid sender) =>
        conversation.Append(sender, Guid.CreateVersion7(), "text", ConversationFixture.Now);

    [Fact]
    public async Task GetMessagesAsync_ReportsOwnershipTheOtherReadMarkAndCanSend()
    {
        var conversation = _f.Conversation();
        MessageEntity[] messages = [Append(conversation, _f.ClientId), Append(conversation, _f.SpecialistUserId)];
        _f.Repository.ListMessagesAsync(conversation.Id, null, null, 50, Arg.Any<CancellationToken>()).Returns(messages);
        _f.Booking(canSend: false);

        var thread = await _f.Queries.GetMessagesAsync(
            _f.ClientId, _f.BookingId, null, null, 50, CancellationToken.None);

        Assert.Equal([true, false], thread.Items.Select(item => item.IsMine));
        Assert.Equal((2L, false), (thread.OtherReadSequence, thread.CanSend));
    }

    [Fact]
    public async Task GetMessagesAsync_NoMessageYet_IsEmptyAndOpen()
    {
        var thread = await _f.Queries.GetMessagesAsync(
            _f.SpecialistUserId, _f.BookingId, null, null, 50, CancellationToken.None);

        Assert.Empty(thread.Items);
        Assert.Equal((0L, true), (thread.OtherReadSequence, thread.CanSend));
    }

    [Fact]
    public async Task ReadingAndMarking_ByAStranger_IsNotFound()
    {
        var stranger = Guid.CreateVersion7();

        await Assert.ThrowsAsync<ConversationNotFoundException>(
            () => _f.Queries.GetMessagesAsync(stranger, _f.BookingId, null, null, 50, CancellationToken.None));
        await Assert.ThrowsAsync<ConversationNotFoundException>(
            () => _f.ReadMarks.MarkReadAsync(stranger, _f.BookingId, 1, CancellationToken.None));
    }

    [Fact]
    public async Task MarkReadAsync_MovesTheCallersMarkAndSaves()
    {
        var conversation = _f.Conversation();
        Append(conversation, _f.ClientId);

        await _f.ReadMarks.MarkReadAsync(_f.SpecialistUserId, _f.BookingId, 9, CancellationToken.None);

        Assert.Equal(1, conversation.SpecialistReadSequence);
        await _f.UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MarkReadAsync_WithoutAConversation_DoesNothing()
    {
        await _f.ReadMarks.MarkReadAsync(_f.ClientId, _f.BookingId, 1, CancellationToken.None);

        await _f.UnitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ListAsync_ReportsUnreadPerViewerWithOneAccountCall()
    {
        var conversation = _f.Conversation();
        Append(conversation, _f.ClientId);
        var last = Append(conversation, _f.ClientId);
        _f.Repository.ListAsync(_f.SpecialistUserId, 1, 20, Arg.Any<CancellationToken>())
            .Returns(([(conversation, last)], 1));

        var page = await _f.Queries.ListAsync(_f.SpecialistUserId, 1, 20, CancellationToken.None);

        var item = Assert.Single(page.Items);
        Assert.Equal((2L, _f.ClientId, false), (item.UnreadCount, item.OtherParty.UserId, item.LastMessage.IsMine));
        await _f.Accounts.Received(1).FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>());
    }
}
