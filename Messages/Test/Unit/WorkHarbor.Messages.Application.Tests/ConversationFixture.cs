using WorkHarbor.Bookings.Contracts;
using WorkHarbor.Identity.Contracts;
using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.Messages.Domain.Entities;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Messages.Application.Tests;

internal sealed class ConversationFixture
{
    public static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    public readonly Guid ClientId = Guid.CreateVersion7();
    public readonly Guid SpecialistUserId = Guid.CreateVersion7();
    public readonly Guid BookingId = Guid.CreateVersion7();

    public readonly IConversationRepository Repository = Substitute.For<IConversationRepository>();
    public readonly IMessagesUnitOfWork UnitOfWork = Substitute.For<IMessagesUnitOfWork>();
    public readonly IBookingLookup Bookings = Substitute.For<IBookingLookup>();
    public readonly IAccountLookup Accounts = Substitute.For<IAccountLookup>();

    public ConversationFixture()
    {
        var clock = Substitute.For<IClock>();
        clock.UtcNow.Returns(Now);
        UnitOfWork.ExecuteInTransactionAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Args().OfType<Func<CancellationToken, Task>>().Single()(CancellationToken.None));
        Accounts.FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Args().OfType<IReadOnlyCollection<Guid>>().Single()
                .ToDictionary(id => id, id => new AccountCard(id, "Name", null, null)));
        Booking(canSend: true);

        var access = new BookingAccess(Bookings);
        Sending = new MessageSendingService(Repository, UnitOfWork, access, clock);
        ReadMarks = new ReadMarkService(Repository, UnitOfWork, access);
        Queries = new ConversationQueryService(Repository, access, Accounts);
    }

    public MessageSendingService Sending { get; }

    public ReadMarkService ReadMarks { get; }

    public ConversationQueryService Queries { get; }

    public void Booking(bool canSend) =>
        Bookings.FindAsync(BookingId, Arg.Any<CancellationToken>())
            .Returns(new BookingLookupResult(BookingId, ClientId, SpecialistUserId, canSend));

    // A stored conversation, returned by both the plain and the locking read.
    public ConversationEntity Conversation()
    {
        var conversation = ConversationEntity.Open(BookingId, ClientId, SpecialistUserId);
        Repository.FindAsync(BookingId, Arg.Any<CancellationToken>()).Returns(conversation);
        Repository.LockAsync(BookingId, Arg.Any<CancellationToken>()).Returns(conversation);

        return conversation;
    }
}
