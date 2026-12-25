namespace WorkHarbor.Specialists.Application.Trades;

public sealed class InvalidTradeSelectionException(string message) : Exception(message);
