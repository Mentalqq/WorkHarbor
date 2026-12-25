using WorkHarbor.Bookings.Application.Lookup;

namespace WorkHarbor.Bookings.Application.Tests;

public class BookingLookupServiceTests
{
    private readonly BookingFixture _f = new();

    [Theory]
    [InlineData(0, true)]
    [InlineData(24, false)]
    public async Task FindAsync_Hold_AllowsMessagesUntilItExpires(int hoursLater, bool expected)
    {
        var booking = _f.Booking(BookingFixture.Now.AddDays(3));
        _f.Clock.UtcNow.Returns(BookingFixture.Now.AddHours(hoursLater));

        var result = await new BookingLookupService(_f.Repository, _f.Clock).FindAsync(booking.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal((_f.ClientId, _f.SpecialistUserId, expected), (result.ClientUserId, result.SpecialistUserId, result.CanSendMessages));
    }

    [Fact]
    public async Task FindAsync_NeverStartedBooking_ClosesMessages()
    {
        var booking = _f.Booking(BookingFixture.Now.AddDays(3));
        booking.Accept(_f.SpecialistUserId, 60, 100m, BookingFixture.Now);
        _f.Clock.UtcNow.Returns(booking.EndsAt.AddHours(24));

        var result = await new BookingLookupService(_f.Repository, _f.Clock).FindAsync(booking.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(result.CanSendMessages);
    }

    [Fact]
    public async Task FindAsync_Unknown_ReturnsNull()
    {
        var result = await new BookingLookupService(_f.Repository, _f.Clock).FindAsync(Guid.CreateVersion7(), CancellationToken.None);

        Assert.Null(result);
    }
}
