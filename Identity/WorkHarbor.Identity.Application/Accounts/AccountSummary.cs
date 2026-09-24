using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;

namespace WorkHarbor.Identity.Application.Accounts;

public sealed record AccountSummary(
    Guid Id,
    string? FullName,
    Role? Role,
    UserLocation? Location,
    bool IsRegistrationComplete)
{
    public static AccountSummary From(UserEntity user) =>
        new(user.Id, user.FullName, user.Role, UserLocation.From(user.Location), user.IsRegistrationComplete);
}
