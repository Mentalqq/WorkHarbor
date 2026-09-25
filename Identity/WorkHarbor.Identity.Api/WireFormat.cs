using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api;

public static class WireFormat
{
    public static bool TryParseRole(string? value, out Role role) => EnumWireFormat.TryParse(value, out role);

    public static bool TryParseExternalProvider(string? value, out AuthProvider provider) =>
        EnumWireFormat.TryParse(value, out provider) && provider != AuthProvider.Phone;
}
