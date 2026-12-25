namespace WorkHarbor.Specialists.Application.Payments;

public sealed class InvalidPaymentMethodsException(string message) : Exception(message);
