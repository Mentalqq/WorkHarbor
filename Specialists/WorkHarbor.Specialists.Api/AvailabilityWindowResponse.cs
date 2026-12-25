using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Application.Availability;

namespace WorkHarbor.Specialists.Api;

public sealed record AvailabilityWindowResponse(string DayOfWeek, TimeOnly Start, TimeOnly End)
{
    public static AvailabilityWindowResponse From(ProfileAvailabilityWindow window) =>
        new(EnumWireFormat.ToWire(window.DayOfWeek), window.Start, window.End);
}
