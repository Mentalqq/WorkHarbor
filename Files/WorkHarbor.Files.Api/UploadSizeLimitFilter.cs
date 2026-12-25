using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using WorkHarbor.Files.Application.Photos;

namespace WorkHarbor.Files.Api;

// A resource filter runs before model binding, so the limit applies while the form is still being read; the
// [RequestSizeLimit] attribute cannot be used because the limit comes from configuration.
public sealed class UploadSizeLimitFilter : IResourceFilter
{
    // Multipart boundaries plus the purpose field; the file itself is capped at MaxUploadBytes by FileStorage.
    private const int MultipartOverheadBytes = 64 * 1024;

    private readonly FilesOptions _options;

    public UploadSizeLimitFilter(FilesOptions options)
    {
        _options = options;
    }

    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var feature = context.HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (feature is { IsReadOnly: false })
            feature.MaxRequestBodySize = (long)_options.MaxUploadBytes + MultipartOverheadBytes;
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
