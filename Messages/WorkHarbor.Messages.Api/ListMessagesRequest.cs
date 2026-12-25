namespace WorkHarbor.Messages.Api;

public sealed record ListMessagesRequest(long? After, long? Before, int? Limit)
{
    public const int DefaultLimit = 50;
    public const int MaxLimit = 100;
}
