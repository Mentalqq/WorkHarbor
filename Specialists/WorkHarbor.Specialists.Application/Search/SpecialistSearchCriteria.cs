namespace WorkHarbor.Specialists.Application.Search;

// OpenAt is set only when the caller asked for "available now".
public sealed record SpecialistSearchCriteria(
    Guid CallerUserId, SpecialistSearchFilter Filter, LocalMoment? OpenAt, PageRequest Page);
