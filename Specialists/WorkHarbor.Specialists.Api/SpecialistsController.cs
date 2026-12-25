using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Api;

[ApiController]
[Authorize]
[Route("api/specialists/me")]
public sealed class SpecialistsController : ControllerBase
{
    private readonly SpecialistProfileService _profiles;
    private readonly SpecialistPhotoService _photos;
    private readonly SpecialistTradeService _trades;
    private readonly SpecialistServiceService _services;
    private readonly AvailabilityService _availability;
    private readonly PaymentMethodService _payments;

    public SpecialistsController(
        SpecialistProfileService profiles,
        SpecialistPhotoService photos,
        SpecialistTradeService trades,
        SpecialistServiceService services,
        AvailabilityService availability,
        PaymentMethodService payments)
    {
        _profiles = profiles;
        _photos = photos;
        _trades = trades;
        _services = services;
        _availability = availability;
        _payments = payments;
    }

    [HttpPost]
    public async Task<ActionResult<SpecialistProfileResponse>> Create(
        CreateProfileRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _profiles.CreateAsync(userId, request.CityId, cancellationToken);
        return CreatedAtAction(nameof(Get), SpecialistProfileResponse.From(profile));
    }

    [HttpGet]
    public async Task<ActionResult<SpecialistProfileResponse>> Get(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _profiles.GetAsync(userId, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPost("publish")]
    public async Task<ActionResult<SpecialistProfileResponse>> Publish(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _profiles.PublishAsync(userId, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPut("city")]
    public async Task<ActionResult<SpecialistProfileResponse>> ChangeCity(
        ChangeCityRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _profiles.ChangeCityAsync(userId, request.CityId, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPut("description")]
    public async Task<ActionResult<SpecialistProfileResponse>> SetDescription(
        SetBioRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _profiles.SetBioAsync(userId, request.Bio, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPost("photos")]
    public async Task<ActionResult<SpecialistProfileResponse>> AddPhoto(
        AddPhotoRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _photos.AddAsync(userId, request.FileId, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPut("trades")]
    public async Task<ActionResult<SpecialistProfileResponse>> SetTrades(
        SetTradesRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        // ValidationActionFilter has already rejected a missing list.
        var profile = await _trades.SetTradesAsync(userId, request.TradeIds ?? [], cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPost("services")]
    public async Task<ActionResult<SpecialistProfileResponse>> AddService(
        AddServiceRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _services.AddAsync(userId, request.CatalogServiceId, request.Price, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPut("services/{id:guid}")]
    public async Task<ActionResult<SpecialistProfileResponse>> ChangeServicePrice(
        Guid id, ChangePriceRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _services.UpdatePriceAsync(userId, id, request.Price, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpDelete("services/{id:guid}")]
    public async Task<IActionResult> RemoveService(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await _services.RemoveAsync(userId, id, cancellationToken);
        return NoContent();
    }

    [HttpPut("availability")]
    public async Task<ActionResult<SpecialistProfileResponse>> SetAvailability(
        SetAvailabilityRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        // ValidationActionFilter has already rejected a missing list, an unknown day and missing times.
        var windows = (request.Windows ?? []).Select(window => new AvailabilityWindowInput(
            EnumWireFormat.TryParse<DayOfWeek>(window.DayOfWeek, out var day) ? day : default,
            window.Start.GetValueOrDefault(),
            window.End.GetValueOrDefault())).ToList();

        var profile = await _availability.SetAsync(userId, windows, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPut("visibility")]
    public async Task<ActionResult<SpecialistProfileResponse>> SetVisibility(
        SetVisibilityRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _profiles.SetVisibilityAsync(userId, request.IsHidden.GetValueOrDefault(), cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpPut("payment-methods")]
    public async Task<ActionResult<SpecialistProfileResponse>> SetPaymentMethods(
        SetPaymentMethodsRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        // ValidationActionFilter has already rejected a missing list and unknown names.
        var methods = (request.Methods ?? []).Select(name => EnumWireFormat.TryParse<PaymentMethod>(name, out var method) ? method : default).ToList();

        var profile = await _payments.SetAsync(userId, methods, cancellationToken);
        return SpecialistProfileResponse.From(profile);
    }

    [HttpDelete("photos/{fileId:guid}")]
    public async Task<IActionResult> RemovePhoto(Guid fileId, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await _photos.RemoveAsync(userId, fileId, cancellationToken);
        return NoContent();
    }
}
