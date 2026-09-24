using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Application.Users;

public sealed class UserProfileService
{
    private readonly IUserRepository _users;
    private readonly IAuthCredentialRepository _credentials;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public UserProfileService(IUserRepository users, IAuthCredentialRepository credentials, IIdentityUnitOfWork unitOfWork)
    {
        _users = users;
        _credentials = credentials;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserProfile> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdAsync(userId, cancellationToken) ?? throw new UserNotFoundException();

        return await ProfileOfAsync(user, cancellationToken);
    }

    public Task<UserProfile> SetFullNameAsync(Guid userId, string fullName, CancellationToken cancellationToken) =>
        UpdateAsync(userId, user => user.SetFullName(fullName), cancellationToken);

    public Task<UserProfile> SetRoleAsync(Guid userId, Role role, CancellationToken cancellationToken) =>
        UpdateAsync(userId, user => user.SetRole(role), cancellationToken);

    public Task<UserProfile> SetLocationAsync(Guid userId, UserLocation location, CancellationToken cancellationToken) =>
        UpdateAsync(
            userId,
            user => user.SetLocation(Location.Create(
                location.CountryCode,
                location.City,
                location.Region,
                location.Address,
                location.Latitude,
                location.Longitude,
                location.PostalCode,
                location.IsAddressPrivate)),
            cancellationToken);

    public Task<UserProfile> SetLanguageAsync(Guid userId, string language, CancellationToken cancellationToken) =>
        UpdateAsync(userId, user => user.SetLanguage(language), cancellationToken);

    private async Task<UserProfile> UpdateAsync(Guid userId, Action<UserEntity> mutate, CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdForUpdateAsync(userId, cancellationToken) ?? throw new UserNotFoundException();

        mutate(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await ProfileOfAsync(user, cancellationToken);
    }

    private async Task<UserProfile> ProfileOfAsync(UserEntity user, CancellationToken cancellationToken)
    {
        var credential = await _credentials.FindByIdAsync(user.AuthCredentialId, cancellationToken) ?? throw new UserNotFoundException();

        return UserProfile.From(user, credential);
    }
}
