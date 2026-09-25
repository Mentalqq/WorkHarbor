namespace WorkHarbor.Specialists.Api;

public sealed record SetTradesRequest(IReadOnlyList<Guid>? TradeIds);
