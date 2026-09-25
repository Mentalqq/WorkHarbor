namespace WorkHarbor.Specialists.Domain.Exceptions;

public sealed class DomainRuleViolationException(string message) : Exception(message);
