namespace WorkHarbor.Identity.Application.Accounts;

public sealed class AccountLimitReachedException(int limit) : Exception($"An auth credential can own at most {limit} accounts.");
