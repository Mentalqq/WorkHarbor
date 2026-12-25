using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Repositories;

// Reads of codes are tracked: every caller mutates the codes it loads.
public sealed class OtpCodeRepository : IOtpCodeRepository
{
    private readonly IdentityModuleDbContext _db;

    public OtpCodeRepository(IdentityModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<OtpCodeEntity>> FindUnconsumedForPhoneAsync(string phone, CancellationToken cancellationToken) =>
        await _db.OtpCodes
            .Where(c => c.Phone == phone && c.ConsumedAt == null)
            .ToListAsync(cancellationToken);

    public Task<OtpCodeEntity?> FindLatestUnconsumedForPhoneAsync(string phone, CancellationToken cancellationToken) =>
        _db.OtpCodes
            .Where(c => c.Phone == phone && c.ConsumedAt == null)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<DateTime>> FindIssueTimesSinceAsync(
        string phone, DateTime since, int maxCount, CancellationToken cancellationToken) =>
        await _db.OtpCodes.AsNoTracking()
            .Where(c => c.Phone == phone && c.CreatedAt > since)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => c.CreatedAt)
            .Take(maxCount)
            .ToListAsync(cancellationToken);

    public Task<DateTime?> FindLatestRedeemedIssueTimeAsync(string phone, CancellationToken cancellationToken) =>
        _db.OtpCodes
            .Where(c => c.Phone == phone && c.RedeemedAt != null)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => (DateTime?)c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<int> DeleteIssuedBeforeAsync(DateTime cutoff, CancellationToken cancellationToken) =>
        _db.OtpCodes.IgnoreQueryFilters().Where(c => c.CreatedAt < cutoff).ExecuteDeleteAsync(cancellationToken);

    public void Add(OtpCodeEntity code) => _db.OtpCodes.Add(code);
}
