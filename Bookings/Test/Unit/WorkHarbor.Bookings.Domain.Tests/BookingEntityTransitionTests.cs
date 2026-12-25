using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.Bookings.Domain.Rules;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Bookings.Domain.Tests;

public class BookingEntityTransitionTests
{
    private static readonly DateTime Now = Bookings.Now;

    private static void Act(BookingEntity booking, string action, Guid actor, DateTime now)
    {
        switch (action)
        {
            case "accept": booking.Accept(actor, 60, 100m, now); break;
            case "decline": booking.Decline(actor, now); break;
            case "cancel": booking.Cancel(actor, now); break;
            case "start": booking.Start(actor, now); break;
            case "complete": booking.Complete(actor, now); break;
            default: throw new ArgumentOutOfRangeException(nameof(action));
        }
    }

    public static TheoryData<BookingStatus, string, bool, BookingStatus> Allowed => new()
    {
        { BookingStatus.Held, "accept", false, BookingStatus.Confirmed },
        { BookingStatus.Held, "decline", false, BookingStatus.Declined },
        { BookingStatus.Held, "cancel", true, BookingStatus.CancelledByClient },
        { BookingStatus.Confirmed, "cancel", true, BookingStatus.CancelledByClient },
        { BookingStatus.Confirmed, "cancel", false, BookingStatus.CancelledBySpecialist },
        { BookingStatus.Confirmed, "start", false, BookingStatus.InProgress },
        { BookingStatus.InProgress, "complete", false, BookingStatus.Done },
    };

    [Theory]
    [MemberData(nameof(Allowed))]
    public void Action_AllowedFromStatus_MovesOn(BookingStatus from, string action, bool byClient, BookingStatus expected)
    {
        var booking = Bookings.In(from);

        Act(booking, action, byClient ? Bookings.Client : Bookings.Specialist, action == "start" ? booking.StartsAt : Now);

        Assert.Equal(expected, booking.Status);
        Assert.Null(booking.ExpiresAt);
    }

    public static TheoryData<BookingStatus, string, bool> Refused
    {
        get
        {
            var data = new TheoryData<BookingStatus, string, bool>();
            var allowed = new HashSet<(BookingStatus, string, bool)>
            {
                (BookingStatus.Held, "accept", false),
                (BookingStatus.Held, "decline", false),
                (BookingStatus.Held, "cancel", true),
                (BookingStatus.Confirmed, "cancel", true),
                (BookingStatus.Confirmed, "cancel", false),
                (BookingStatus.Confirmed, "start", false),
                (BookingStatus.InProgress, "complete", false),
            };

            foreach (var status in Enum.GetValues<BookingStatus>().Where(s => s is not (BookingStatus.Expired or BookingStatus.NotStarted)))
            {
                foreach (var action in new[] { "accept", "decline", "cancel", "start", "complete" })
                {
                    foreach (var byClient in new[] { true, false })
                    {
                        // Only the specialist has any right to the other actions: that refusal is tested separately.
                        if (byClient && action != "cancel")
                            continue;
                        if (!allowed.Contains((status, action, byClient)))
                            data.Add(status, action, byClient);
                    }
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Refused))]
    public void Action_NotAllowedFromStatus_ThrowsAndKeepsStatus(BookingStatus from, string action, bool byClient)
    {
        var booking = Bookings.In(from);

        Assert.Throws<BookingActionNotAllowedException>(
            () => Act(booking, action, byClient ? Bookings.Client : Bookings.Specialist, Now));
        Assert.Equal(from, booking.Status);
    }

    [Theory]
    [InlineData("accept")]
    [InlineData("decline")]
    [InlineData("start")]
    [InlineData("complete")]
    public void SpecialistAction_ByClient_Throws(string action)
    {
        Assert.Throws<BookingActorNotAllowedException>(() => Act(Bookings.Held(), action, Bookings.Client, Now));
    }

    [Theory]
    [InlineData("accept")]
    [InlineData("decline")]
    [InlineData("cancel")]
    [InlineData("start")]
    [InlineData("complete")]
    public void Action_ByStranger_Throws(string action)
    {
        Assert.Throws<BookingActorNotAllowedException>(() => Act(Bookings.Held(), action, Bookings.Stranger, Now));
    }

    [Theory]
    [InlineData("accept", false)]
    [InlineData("decline", false)]
    [InlineData("cancel", true)]
    public void Action_OnHoldAtItsExpiry_IsRefused(string action, bool byClient)
    {
        var booking = Bookings.Held();

        Assert.Throws<BookingActionNotAllowedException>(
            () => Act(booking, action, byClient ? Bookings.Client : Bookings.Specialist, Now.AddHours(24)));
    }

    [Fact]
    public void Accept_JustBeforeExpiry_Confirms()
    {
        var booking = Bookings.Held();

        booking.Accept(Bookings.Specialist, 60, 100m, Now.AddHours(24).AddTicks(-1));

        Assert.Equal(BookingStatus.Confirmed, booking.Status);
    }

    [Fact]
    public void Accept_SetsTheAgreedLengthAndRoundedPrice()
    {
        var booking = Bookings.Held();

        booking.Accept(Bookings.Specialist, 1440, 250.005m, Now);

        Assert.Equal(booking.StartsAt.AddMinutes(1440), booking.EndsAt);
        Assert.Equal(250.01m, booking.Price);
    }

    [Theory]
    [InlineData(14, 100)]
    [InlineData(1441, 100)]
    [InlineData(60, 0)]
    [InlineData(60, -1)]
    [InlineData(60, 10_000_000)]
    public void Accept_DurationOrPriceOutOfRange_Throws(int minutes, int price)
    {
        var booking = Bookings.Held();

        Assert.Throws<DomainRuleViolationException>(() => booking.Accept(Bookings.Specialist, minutes, price, Now));
        Assert.Equal(BookingStatus.Held, booking.Status);
    }

    [Theory]
    [InlineData(BookingStatus.Held, false)]
    [InlineData(BookingStatus.Declined, false)]
    [InlineData(BookingStatus.Confirmed, true)]
    [InlineData(BookingStatus.InProgress, true)]
    [InlineData(BookingStatus.Done, true)]
    [InlineData(BookingStatus.CancelledByClient, false)]
    [InlineData(BookingStatus.CancelledBySpecialist, false)]
    public void AddressFor_Specialist_OnlyWhileConfirmedOrLater(BookingStatus status, bool visible)
    {
        var booking = Bookings.In(status);

        Assert.Equal(visible ? "1 Nile Street" : null, booking.AddressFor(Bookings.Specialist, Now));
        Assert.Equal("1 Nile Street", booking.AddressFor(Bookings.Client, Now));
        Assert.Null(booking.AddressFor(Bookings.Stranger, Now));
    }

    [Theory]
    [InlineData(BookingStatus.Held, true)]
    [InlineData(BookingStatus.Confirmed, true)]
    [InlineData(BookingStatus.InProgress, true)]
    [InlineData(BookingStatus.Done, true)]
    [InlineData(BookingStatus.Declined, false)]
    [InlineData(BookingStatus.CancelledByClient, false)]
    [InlineData(BookingStatus.CancelledBySpecialist, false)]
    public void CanSendMessages_DependsOnStatus(BookingStatus status, bool expected)
    {
        Assert.Equal(expected, Bookings.In(status).CanSendMessages(Now));
    }

    [Fact]
    public void Start_ExactlyTwoHoursBefore_Starts()
    {
        var booking = Bookings.In(BookingStatus.Confirmed);

        booking.Start(Bookings.Specialist, booking.StartsAt.AddHours(-2));

        Assert.Equal(BookingStatus.InProgress, booking.Status);
    }

    [Fact]
    public void Start_MoreThanTwoHoursBefore_IsRefused()
    {
        var booking = Bookings.In(BookingStatus.Confirmed);

        Assert.Throws<BookingStartTooEarlyException>(
            () => booking.Start(Bookings.Specialist, booking.StartsAt.AddHours(-2).AddTicks(-1)));
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
    }

    [Theory]
    [InlineData("start", false)]
    [InlineData("cancel", false)]
    [InlineData("cancel", true)]
    [InlineData("accept", false)]
    [InlineData("decline", false)]
    [InlineData("complete", false)]
    public void Action_OnANeverStartedBooking_IsRefused(string action, bool byClient)
    {
        var booking = Bookings.In(BookingStatus.Confirmed);

        Assert.Throws<BookingActionNotAllowedException>(
            () => Act(booking, action, byClient ? Bookings.Client : Bookings.Specialist, booking.EndsAt.AddHours(24)));
    }

    [Fact]
    public void NeverStarted_ClosesMessagesAndHidesTheAddressFromTheSpecialist()
    {
        var booking = Bookings.In(BookingStatus.Confirmed);
        var later = booking.EndsAt.AddHours(24);

        Assert.Equal(BookingStatus.NotStarted, booking.EffectiveStatus(later));
        Assert.False(booking.CanSendMessages(later));
        Assert.Null(booking.AddressFor(Bookings.Specialist, later));
        Assert.Equal("1 Nile Street", booking.AddressFor(Bookings.Client, later));
    }

    [Fact]
    public void CanStart_IsOnlyForTheSpecialistInsideTheWindow()
    {
        var booking = Bookings.In(BookingStatus.Confirmed);

        Assert.True(booking.CanStart(Bookings.Specialist, booking.StartsAt));
        Assert.False(booking.CanStart(Bookings.Client, booking.StartsAt));
        Assert.False(booking.CanStart(Bookings.Specialist, booking.StartsAt.AddHours(-3)));
        Assert.False(booking.CanStart(Bookings.Specialist, booking.EndsAt.AddHours(24)));
    }

    [Fact]
    public void CanSendMessages_OverdueHold_IsFalse()
    {
        Assert.False(Bookings.Held().CanSendMessages(Now.AddHours(24)));
    }
}
