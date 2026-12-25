using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Application.Otp;

public interface IOtpCodeRepository
{
    Task<IReadOnlyList<OtpCodeEntity>> FindUnconsumedForPhoneAsync(string phone, CancellationToken cancellationToken);

    Task<OtpCodeEntity?> FindLatestUnconsumedForPhoneAsync(string phone, CancellationToken cancellationToken);

    // Issue times strictly after `since`, newest first, at most `maxCount`; consumed and superseded codes count too.
    Task<IReadOnlyList<DateTime>> FindIssueTimesSinceAsync(
        string phone, DateTime since, int maxCount, CancellationToken cancellationToken);

    // Issue time of the newest code that signed someone in.
    Task<DateTime?> FindLatestRedeemedIssueTimeAsync(string phone, CancellationToken cancellationToken);

    // Hard delete.
    Task<int> DeleteIssuedBeforeAsync(DateTime cutoff, CancellationToken cancellationToken);

    void Add(OtpCodeEntity code);
}
