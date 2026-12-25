using WorkHarbor.Messages.Domain.Entities;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Messages.Domain.Tests;

public class ConversationEntityTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);
    private readonly Guid _client = Guid.CreateVersion7();
    private readonly Guid _specialist = Guid.CreateVersion7();
    private readonly ConversationEntity _conversation;

    public ConversationEntityTests()
    {
        _conversation = ConversationEntity.Open(Guid.CreateVersion7(), _client, _specialist);
    }

    private MessageEntity Send(Guid sender, string body = "hello") =>
        _conversation.Append(sender, Guid.CreateVersion7(), body, Now);

    [Fact]
    public void Append_NumbersMessagesFromOne()
    {
        var sequences = new[] { Send(_client), Send(_specialist), Send(_client) }.Select(message => message.Sequence);

        Assert.Equal([1L, 2L, 3L], sequences);
        Assert.Equal((3L, Now), (_conversation.LastSequence, _conversation.LastMessageAt));
    }

    [Fact]
    public void Append_MarksTheSendersSideReadUpToTheMessage()
    {
        Send(_specialist);
        Send(_specialist);

        Send(_client);

        Assert.Equal(3, _conversation.ReadSequenceOf(_client));
        Assert.Equal(2, _conversation.ReadSequenceOf(_specialist));
        Assert.Equal(0, _conversation.UnreadCountFor(_client));
        Assert.Equal(1, _conversation.UnreadCountFor(_specialist));
    }

    [Fact]
    public void Append_TrimsTheBody()
    {
        Assert.Equal("hi", Send(_client, "  hi \n").Body);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2001)]
    public void Append_BodyOutOfRange_ThrowsAndAddsNothing(int length)
    {
        Assert.Throws<DomainRuleViolationException>(() => Send(_client, new string('a', length)));
        Assert.Equal(0, _conversation.LastSequence);
    }

    [Fact]
    public void Append_LongestBody_IsAccepted()
    {
        Assert.Equal(2000, Send(_client, new string('a', 2000)).Body.Length);
    }

    [Fact]
    public void Append_ByAStranger_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => Send(Guid.CreateVersion7()));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 3)]
    [InlineData(99, 3)]
    [InlineData(0, 0)]
    public void MarkRead_StopsAtTheLastMessage(long sequence, long expected)
    {
        Send(_client);
        Send(_client);
        Send(_client);

        _conversation.MarkRead(_specialist, sequence);

        Assert.Equal(expected, _conversation.ReadSequenceOf(_specialist));
    }

    [Fact]
    public void MarkRead_NeverMovesBackwards()
    {
        Send(_client);
        Send(_client);
        _conversation.MarkRead(_specialist, 2);

        _conversation.MarkRead(_specialist, 1);

        Assert.Equal(2, _conversation.ReadSequenceOf(_specialist));
    }

    [Fact]
    public void Open_WithOneParticipantTwice_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => ConversationEntity.Open(Guid.CreateVersion7(), _client, _client));
    }
}
