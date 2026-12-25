namespace WorkHarbor.Bookings.Infrastructure.Persistence;

// EF cannot model an exclusion constraint: the Initial migration runs this by hand, so re-add the call after regenerating it.
public static class BookingOverlapConstraint
{
    public const string Name = "ex_bookings_specialist_id_time";

    // The numbers are BookingRules.BlockingStatuses.
    public const string CreateSql = $"""
        CREATE EXTENSION IF NOT EXISTS btree_gist;
        ALTER TABLE {BookingsModuleDbContext.Schema}.bookings ADD CONSTRAINT {Name}
            EXCLUDE USING gist (specialist_id WITH =, tstzrange(starts_at, ends_at) WITH &&)
            WHERE (status IN (1, 2, 3) AND deleted_at IS NULL);
        """;
}
