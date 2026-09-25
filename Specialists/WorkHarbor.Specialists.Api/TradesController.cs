using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Specialists.Application.Catalog;

namespace WorkHarbor.Specialists.Api;

[ApiController]
[Authorize]
[Route("api/trades")]
public sealed class TradesController : ControllerBase
{
    private readonly TradeCatalogService _catalog;

    public TradesController(TradeCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<ActionResult<List<TradeResponse>>> List(CancellationToken cancellationToken)
    {
        var trades = await _catalog.ListAsync(cancellationToken);
        return trades.Select(TradeResponse.From).ToList();
    }
}
