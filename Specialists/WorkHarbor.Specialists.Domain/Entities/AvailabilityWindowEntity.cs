using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class AvailabilityWindowEntity : BaseEntity
{
    public const int MaxWindowsPerDay = 5;

    public Guid SpecialistProfileId { get; private set; }

    public DayOfWeek DayOfWeek { get; private set; }

    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    // An end earlier than the start runs into the next morning and belongs to the day it starts on.
    public bool IsOvernight => EndTime < StartTime;

    private AvailabilityWindowEntity(Guid specialistProfileId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        SpecialistProfileId = specialistProfileId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }

    public static AvailabilityWindowEntity Create(
        Guid specialistProfileId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        if (specialistProfileId == Guid.Empty)
            throw new DomainRuleViolationException("A window belongs to a specialist profile.");
        if (!Enum.IsDefined(dayOfWeek))
            throw new DomainRuleViolationException("Unknown day of the week.");
        if (!IsWholeMinute(startTime) || !IsWholeMinute(endTime))
            throw new DomainRuleViolationException("Window times must be whole minutes.");
        if (startTime == endTime)
            throw new DomainRuleViolationException("A window must start and end at different times.");

        return new AvailabilityWindowEntity(specialistProfileId, dayOfWeek, startTime, endTime);
    }

    // Start inclusive, end exclusive. Translated to SQL in SpecialistSearchQuery: change both.
    public bool Covers(DayOfWeek day, TimeOnly time)
    {
        if (day == DayOfWeek)
            return time >= StartTime && (IsOvernight || time < EndTime);

        return IsOvernight && DayOfWeek == DayBefore(day) && time < EndTime;
    }

    public static DayOfWeek DayBefore(DayOfWeek day) => (DayOfWeek)(((int)day + 6) % 7);

    private static bool IsWholeMinute(TimeOnly time) => time.Ticks % TimeSpan.TicksPerMinute == 0;
}
