using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Availability;

public sealed record ProfileAvailabilityWindow(DayOfWeek DayOfWeek, TimeOnly Start, TimeOnly End)
{
    public static IReadOnlyList<ProfileAvailabilityWindow> InWeekOrder(IEnumerable<AvailabilityWindowEntity> windows) =>
        windows
            .OrderBy(window => ((int)window.DayOfWeek + 6) % 7)
            .ThenBy(window => window.StartTime)
            .Select(window => new ProfileAvailabilityWindow(window.DayOfWeek, window.StartTime, window.EndTime))
            .ToList();
}
