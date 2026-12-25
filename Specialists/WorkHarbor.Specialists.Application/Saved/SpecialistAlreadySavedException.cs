namespace WorkHarbor.Specialists.Application.Saved;

public sealed class SpecialistAlreadySavedException(Exception innerException)
    : Exception("Specialist already saved.", innerException);
