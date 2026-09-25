namespace WorkHarbor.Specialists.Api;

public sealed record SetPaymentMethodsRequest(IReadOnlyList<string>? Methods);
