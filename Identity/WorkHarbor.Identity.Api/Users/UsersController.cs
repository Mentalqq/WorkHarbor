using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api.Users;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly UserProfileService _profiles;

    public UsersController(UserProfileService profiles)
    {
        _profiles = profiles;
    }

    [HttpGet("me")]
    public async Task<ActionResult<CurrentUserResponse>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var profile = await _profiles.GetAsync(userId, cancellationToken);
        return CurrentUserResponse.From(profile);
    }

    [HttpPut("me/profile")]
    public async Task<ActionResult<CurrentUserResponse>> UpdateProfile(
        UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var profile = await _profiles.SetFullNameAsync(userId, request.FullName, cancellationToken);
        return CurrentUserResponse.From(profile);
    }

    [HttpPut("me/role")]
    public async Task<ActionResult<CurrentUserResponse>> UpdateRole(UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        // ValidationActionFilter has already rejected an unknown role, so the parse always succeeds here.
        if (!WireFormat.TryParseRole(request.Role, out var role))
            throw new InvalidOperationException("Validation let an unknown role through.");

        var profile = await _profiles.SetRoleAsync(userId, role, cancellationToken);
        return CurrentUserResponse.From(profile);
    }

    [HttpPut("me/location")]
    public async Task<ActionResult<CurrentUserResponse>> UpdateLocation(
        UpdateLocationRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        // ValidationActionFilter has already rejected missing coordinates, so both have values here.
        var location = new UserLocation(
            request.CountryCode,
            request.City,
            request.Region,
            request.Address,
            request.Latitude.GetValueOrDefault(),
            request.Longitude.GetValueOrDefault(),
            request.PostalCode,
            request.IsAddressPrivate);

        var profile = await _profiles.SetLocationAsync(userId, location, cancellationToken);
        return CurrentUserResponse.From(profile);
    }

    [HttpPut("me/photo")]
    public async Task<ActionResult<CurrentUserResponse>> SetPhoto(SetPhotoRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var profile = await _profiles.SetPhotoAsync(userId, request.FileId, cancellationToken);
        return CurrentUserResponse.From(profile);
    }

    [HttpDelete("me/photo")]
    public async Task<ActionResult<CurrentUserResponse>> ClearPhoto(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var profile = await _profiles.ClearPhotoAsync(userId, cancellationToken);
        return CurrentUserResponse.From(profile);
    }

    [HttpPut("me/language")]
    public async Task<ActionResult<CurrentUserResponse>> UpdateLanguage(
        UpdateLanguageRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var profile = await _profiles.SetLanguageAsync(userId, request.Language, cancellationToken);
        return CurrentUserResponse.From(profile);
    }
}
