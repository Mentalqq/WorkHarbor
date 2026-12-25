using WorkHarbor.Identity.Contracts;

namespace WorkHarbor.Specialists.Application.Search;

public sealed class SpecialistCardBuilder
{
    private readonly IAccountLookup _accounts;

    public SpecialistCardBuilder(IAccountLookup accounts)
    {
        _accounts = accounts;
    }

    public async Task<SpecialistCardPage> BuildAsync(
        SpecialistRowPage rows,
        PageRequest page,
        IReadOnlyDictionary<Guid, string> currencyByCity,
        CancellationToken cancellationToken)
    {
        var accounts = await _accounts.FindManyAsync(rows.Rows.Select(row => row.UserId).ToList(), cancellationToken);

        var cards = rows.Rows.Select(row =>
        {
            var account = accounts.GetValueOrDefault(row.UserId);
            return new SpecialistCard(
                row.Id,
                account?.FullName,
                account?.PhotoFileId,
                account?.ExternalPhotoUrl,
                BioSnippet.From(row.Bio),
                row.TradeIds,
                row.FromPrice,
                currencyByCity[row.CityId],
                row.IsSaved);
        }).ToList();

        return new SpecialistCardPage(cards, page.Page, page.PageSize, rows.Total);
    }
}
