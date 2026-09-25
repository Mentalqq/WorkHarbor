using WorkHarbor.SharedKernel;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class SpecialistPhotoEntity : BaseEntity
{
    public const int MaxWorkPhotos = 5;

    public Guid SpecialistProfileId { get; private set; }

    public Guid FileId { get; private set; }

    public int Position { get; private set; }

    private SpecialistPhotoEntity(Guid specialistProfileId, Guid fileId, int position)
    {
        SpecialistProfileId = specialistProfileId;
        FileId = fileId;
        Position = position;
    }

    public static SpecialistPhotoEntity Create(Guid specialistProfileId, Guid fileId, int position)
    {
        if (specialistProfileId == Guid.Empty)
            throw new DomainRuleViolationException("A photo belongs to a specialist profile.");
        if (fileId == Guid.Empty)
            throw new DomainRuleViolationException("A photo is a stored file.");
        if (position < 0)
            throw new DomainRuleViolationException("Photo position must not be negative.");

        return new SpecialistPhotoEntity(specialistProfileId, fileId, position);
    }
}
