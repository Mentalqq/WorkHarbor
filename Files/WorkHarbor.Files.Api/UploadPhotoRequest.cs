namespace WorkHarbor.Files.Api;

public sealed record UploadPhotoRequest(IFormFile File, string Purpose);
