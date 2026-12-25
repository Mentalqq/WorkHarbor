namespace WorkHarbor.SharedKernel.Exceptions;

public sealed class DomainRuleViolationException(string message) : Exception(message);
