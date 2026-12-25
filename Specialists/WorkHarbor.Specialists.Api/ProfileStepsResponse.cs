using WorkHarbor.Specialists.Application.Profiles;

namespace WorkHarbor.Specialists.Api;

public sealed record ProfileStepsResponse(bool Name, bool Description, bool Services, bool Availability, bool PayMethods)
{
    public static ProfileStepsResponse From(ProfileSteps steps) =>
        new(steps.Name, steps.Description, steps.Services, steps.Availability, steps.PayMethods);
}
