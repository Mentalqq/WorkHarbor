using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Api;

[ApiController]
[Authorize]
[Route("api/specialists")]
public sealed class SpecialistSearchController : ControllerBase
{
    private readonly SpecialistSearchService _search;
    private readonly PublicProfileService _profiles;

    public SpecialistSearchController(SpecialistSearchService search, PublicProfileService profiles)
    {
        _search = search;
        _profiles = profiles;
    }

    [HttpGet]
    public async Task<ActionResult<SpecialistPageResponse>> Search(
        [FromQuery] SpecialistSearchQueryRequest query, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        // ValidationActionFilter has already rejected unknown payment method and sort names.
        PaymentMethod? paymentMethod = EnumWireFormat.TryParse<PaymentMethod>(query.PaymentMethod, out var method) ? method : null;
        var sort = EnumWireFormat.TryParse<SpecialistSort>(query.Sort, out var parsed) ? parsed : SpecialistSort.Recommended;
        var filter = new SpecialistSearchFilter(
            query.CityId,
            query.TradeId,
            query.MinPrice,
            query.MaxPrice,
            paymentMethod,
            query.AvailableNow == true,
            sort);

        var page = await _search.SearchAsync(userId, filter, PageRequest.From(query.Page, query.PageSize), cancellationToken);
        return SpecialistPageResponse.From(page);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PublicProfileResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var profile = await _profiles.GetAsync(userId, id, cancellationToken);
        return PublicProfileResponse.From(profile);
    }
}
