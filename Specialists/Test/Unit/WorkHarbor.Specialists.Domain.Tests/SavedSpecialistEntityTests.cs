using WorkHarbor.SharedKernel.Exceptions;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Domain.Tests;

public class SavedSpecialistEntityTests
{
    [Fact]
    public void Create_EmptyUserId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => SavedSpecialistEntity.Create(Guid.Empty, Guid.CreateVersion7()));
    }

    [Fact]
    public void Create_EmptyProfileId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => SavedSpecialistEntity.Create(Guid.CreateVersion7(), Guid.Empty));
    }
}
