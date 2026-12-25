using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Domain.Enums;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Notifications.Api;

[ApiController]
[Authorize]
[Route("api/notification-preferences")]
public sealed class NotificationPreferencesController : ControllerBase
{
    private readonly NotificationPreferenceService _preferences;

    public NotificationPreferencesController(NotificationPreferenceService preferences)
    {
        _preferences = preferences;
    }

    [HttpGet]
    public async Task<ActionResult<NotificationPreferencesResponse>> Get(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var preferences = await _preferences.GetAsync(userId, cancellationToken);
        return NotificationPreferencesResponse.From(preferences);
    }

    [HttpPut]
    public async Task<ActionResult<NotificationPreferencesResponse>> Set(
        SetPreferencesRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        // ValidationActionFilter has already rejected a missing list, unknown categories and missing flags.
        var changes = (request.Categories ?? []).Select(item => new CategoryPreference(
            EnumWireFormat.TryParse<NotificationCategory>(item.Category, out var category) ? category : default,
            item.Push.GetValueOrDefault(),
            item.Sound.GetValueOrDefault())).ToList();

        var preferences = await _preferences.SetAsync(userId, changes, cancellationToken);
        return NotificationPreferencesResponse.From(preferences);
    }
}
