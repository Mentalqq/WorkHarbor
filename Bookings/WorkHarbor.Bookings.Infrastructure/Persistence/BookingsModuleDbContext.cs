using Microsoft.EntityFrameworkCore;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Bookings.Infrastructure.Persistence;

public sealed class BookingsModuleDbContext : ModuleDbContext
{
    public const string Schema = "bookings";

    public BookingsModuleDbContext(DbContextOptions<BookingsModuleDbContext> options, IClock clock)
        : base(options, clock, Schema)
    {
    }

    public DbSet<BookingEntity> Bookings => Set<BookingEntity>();
}
