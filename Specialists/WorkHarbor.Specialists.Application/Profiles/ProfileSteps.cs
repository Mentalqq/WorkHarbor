namespace WorkHarbor.Specialists.Application.Profiles;

public sealed record ProfileSteps(bool Name, bool Description, bool Services, bool Availability, bool PayMethods)
{
    // Availability is optional: without windows the specialist just cannot be booked directly.
    public IReadOnlyList<string> MissingForPublishing()
    {
        var missing = new List<string>();
        if (!Name)
            missing.Add("name");
        if (!Description)
            missing.Add("description");
        if (!Services)
            missing.Add("services");
        if (!PayMethods)
            missing.Add("payMethods");

        return missing;
    }
}
