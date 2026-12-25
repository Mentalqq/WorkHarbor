using WorkHarbor.Bookings.Infrastructure.Persistence;

namespace WorkHarbor.Architecture.Tests;

// Regenerating the migration silently drops the hand-written constraint; nothing else would notice until two bookings overlap.
public class BookingOverlapMigrationTests
{
    [Fact]
    public void InitialBookingsMigration_CreatesTheOverlapConstraint()
    {
        var folder = Path.Combine(
            SolutionLocator.Root(), "Bookings", "WorkHarbor.Bookings.Infrastructure", "Persistence", "Migrations");

        var initial = Assert.Single(
            Directory.GetFiles(folder, "*_InitialBookings.cs"), file => !file.EndsWith(".Designer.cs", StringComparison.Ordinal));

        Assert.Contains(
            $"migrationBuilder.Sql({nameof(BookingOverlapConstraint)}.{nameof(BookingOverlapConstraint.CreateSql)})",
            File.ReadAllText(initial),
            StringComparison.Ordinal);
    }
}
