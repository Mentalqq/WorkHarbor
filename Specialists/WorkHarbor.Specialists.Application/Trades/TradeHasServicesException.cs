namespace WorkHarbor.Specialists.Application.Trades;

public sealed class TradeHasServicesException() : Exception("A trade that still has services cannot be removed.");
