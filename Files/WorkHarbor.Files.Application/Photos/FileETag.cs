using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Application.Photos;

// Bytes never change for an id, so id plus variant is a complete validator.
public static class FileETag
{
    public static string For(Guid fileId, FileVariant variant) =>
        variant == FileVariant.Thumbnail ? $"\"{fileId:N}-thumb\"" : $"\"{fileId:N}\"";
}
