namespace WorkHarbor.Identity.Domain.Exceptions;

public sealed class DomainRuleViolationException(string message) : Exception(message);
