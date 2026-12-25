using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Net.Http.Headers;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Files.Api;

[ApiController]
[Authorize]
[Route("api/files/photos")]
public sealed class FilesController : ControllerBase
{
    private const string ImmutableCacheControl = "private, max-age=31536000, immutable";

    private readonly IFileStorage _storage;
    private readonly UnattachedPhotoDeleter _deleter;

    public FilesController(IFileStorage storage, UnattachedPhotoDeleter deleter)
    {
        _storage = storage;
        _deleter = deleter;
    }

    [HttpPost]
    [EnableRateLimiting(FileRateLimitPolicies.Upload)]
    [Consumes("multipart/form-data")]
    [ServiceFilter(typeof(UploadSizeLimitFilter))]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<UploadPhotoResponse>> Upload(
        [FromForm] UploadPhotoRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await using var content = request.File.OpenReadStream();
        var stored = await _storage.SaveAsync(FilePurposeNames.Parse(request.Purpose), userId, content, cancellationToken);

        return CreatedAtAction(nameof(Get), new { id = stored.FileId }, new UploadPhotoResponse(stored.FileId));
    }

    [HttpGet("{id:guid}")]
    [Produces("image/webp")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, [FromQuery] FileVariant variant, CancellationToken cancellationToken)
    {
        var file = await _storage.OpenAsync(id, variant, cancellationToken);
        if (file is null)
            return NotFound();

        Response.Headers.CacheControl = ImmutableCacheControl;

        // The result itself answers If-None-Match with 304.
        return File(file.Bytes, file.ContentType, lastModified: null, entityTag: EntityTagHeaderValue.Parse(file.ETag));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await _deleter.DeleteAsync(id, userId, cancellationToken);
        return NoContent();
    }
}
