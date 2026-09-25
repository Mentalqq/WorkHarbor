using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Services;

public sealed class ServiceLimitReachedException()
    : Exception($"A profile holds at most {SpecialistServiceEntity.MaxPerProfile} services.");
