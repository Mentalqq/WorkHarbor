using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace WorkHarbor.SharedKernel.Persistence;

// datetime2 carries no Kind; every persisted DateTime is UTC by convention, so re-tag on read.
public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter() : base(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    {
    }
}
