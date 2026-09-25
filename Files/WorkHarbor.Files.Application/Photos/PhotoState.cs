using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Application.Photos;

public sealed record PhotoState(Guid OwnerUserId, FilePurpose Purpose, bool IsAttached);
