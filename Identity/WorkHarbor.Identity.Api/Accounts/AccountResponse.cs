using WorkHarbor.Identity.Api.Users;
using WorkHarbor.Identity.Application.Accounts;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api.Accounts;

public sealed record AccountResponse(
    Guid Id,
    string? FullName,
    string? Role,
    LocationResponse? Location,
    bool IsRegistrationComplete)
{
    public static AccountResponse From(AccountSummary account) =>
        new(
            account.Id,
            account.FullName,
            account.Role is { } role ? EnumWireFormat.ToWire(role) : null,
            account.Location is null ? null : LocationResponse.From(account.Location),
            account.IsRegistrationComplete);
}
