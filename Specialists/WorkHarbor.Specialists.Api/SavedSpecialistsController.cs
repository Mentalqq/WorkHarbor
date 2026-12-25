using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Application.Saved;
using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Api;

[ApiController]
[Authorize]
[Route("api/specialists")]
public sealed class SavedSpecialistsController : ControllerBase
{
    private readonly SavedSpecialistService _saved;

    public SavedSpecialistsController(SavedSpecialistService saved)
    {
        _saved = saved;
    }

    [HttpGet("saved")]
    public async Task<ActionResult<SpecialistPageResponse>> List(
        [FromQuery] SavedSpecialistsQueryRequest query, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var page = await _saved.ListAsync(userId, PageRequest.From(query.Page, query.PageSize), cancellationToken);
        return SpecialistPageResponse.From(page);
    }

    [HttpPut("{id:guid}/saved")]
    public async Task<IActionResult> Save(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await _saved.SaveAsync(userId, id, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}/saved")]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await _saved.RemoveAsync(userId, id, cancellationToken);
        return NoContent();
    }
}
