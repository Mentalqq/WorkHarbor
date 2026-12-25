using Microsoft.Extensions.Logging;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Application.Users;

public sealed partial class UserProfileService
{
    private readonly IUserRepository _users;
    private readonly IAuthCredentialRepository _credentials;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly IFileStorage _files;
    private readonly ILogger<UserProfileService> _logger;

    public UserProfileService(
        IUserRepository users,
        IAuthCredentialRepository credentials,
        IIdentityUnitOfWork unitOfWork,
        IFileStorage files,
        ILogger<UserProfileService> logger)
    {
        _users = users;
        _credentials = credentials;
        _unitOfWork = unitOfWork;
        _files = files;
        _logger = logger;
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

    // Attach before saving: a cross-module call cannot be atomic, and a leaked attached file is harmless where a row pointing at a swept file is not.
    public async Task<UserProfile> SetPhotoAsync(Guid userId, Guid fileId, CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdForUpdateAsync(userId, cancellationToken) ?? throw new UserNotFoundException();
        if (user.PhotoFileId == fileId)
            return await ProfileOfAsync(user, cancellationToken);

        await _files.MarkAttachedAsync(FilePurpose.ProfilePhoto, fileId, userId, cancellationToken);

        return await ReplacePhotoAsync(user, u => u.SetPhoto(fileId), cancellationToken);
    }

    public async Task<UserProfile> ClearPhotoAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdForUpdateAsync(userId, cancellationToken) ?? throw new UserNotFoundException();

        return await ReplacePhotoAsync(user, u => u.ClearPhoto(), cancellationToken);
    }

    private async Task<UserProfile> ReplacePhotoAsync(UserEntity user, Action<UserEntity> mutate, CancellationToken cancellationToken)
    {
        var userId = user.Id;
        var previous = user.PhotoFileId;
        mutate(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (previous is { } oldFileId && oldFileId != user.PhotoFileId)
            await DeleteFileQuietlyAsync(oldFileId, userId, cancellationToken);

        return await ProfileOfAsync(user, cancellationToken);
    }

    // The row already points elsewhere; a failed delete only leaves an orphan that the orphan sweep does not cover, so it is logged.
    private async Task DeleteFileQuietlyAsync(Guid fileId, Guid ownerUserId, CancellationToken cancellationToken)
    {
        try
        {
            await _files.DeleteAsync(fileId, ownerUserId, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogPhotoDeleteFailed(_logger, ex, fileId);
        }
    }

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

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not delete replaced profile photo {FileId}")]
    private static partial void LogPhotoDeleteFailed(ILogger logger, Exception exception, Guid fileId);
}
