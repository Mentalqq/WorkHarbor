using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Queries;

public sealed class SpecialistSearchQuery : ISpecialistSearchQuery
{
    private readonly SpecialistsModuleDbContext _db;

    public SpecialistSearchQuery(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<SpecialistRowPage> SearchAsync(
        SpecialistSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var filter = criteria.Filter;
        var services = CountedServices(filter.TradeId);

        var profiles = ListedProfiles()
            .Where(p => p.CityId == filter.CityId && p.UserId != criteria.CallerUserId);

        if (filter.TradeId is { } tradeId)
        {
            profiles = profiles.Where(p => _db.SpecialistTrades.Any(t => t.SpecialistProfileId == p.Id && t.TradeId == tradeId)
                && _db.Trades.Any(t => t.Id == tradeId && t.IsEnabled));
        }

        if (filter.MinPrice is not null || filter.MaxPrice is not null)
        {
            var inRange = services;
            if (filter.MinPrice is { } min)
                inRange = inRange.Where(s => s.Price >= min);
            if (filter.MaxPrice is { } max)
                inRange = inRange.Where(s => s.Price <= max);

            profiles = profiles.Where(p => inRange.Any(s => s.SpecialistProfileId == p.Id));
        }

        if (filter.PaymentMethod is { } method)
        {
            profiles = profiles.Where(p =>
                _db.SpecialistPaymentMethods.Any(m => m.SpecialistProfileId == p.Id && m.Method == method));
        }

        if (criteria.OpenAt is { } openAt)
        {
            var day = openAt.Day;
            var time = openAt.Time;
            var dayBefore = AvailabilityWindowEntity.DayBefore(day);

            // SQL form of AvailabilityWindowEntity.Covers.
            profiles = profiles.Where(p => _db.AvailabilityWindows.Any(w => w.SpecialistProfileId == p.Id
                && ((w.DayOfWeek == day && time >= w.StartTime && (w.EndTime < w.StartTime || time < w.EndTime))
                    || (w.DayOfWeek == dayBefore && w.EndTime < w.StartTime && time < w.EndTime))));
        }

        var total = await profiles.CountAsync(cancellationToken);

        var ordered = filter.Sort switch
        {
            SpecialistSort.PriceLow => profiles
                .OrderBy(p => services.Where(s => s.SpecialistProfileId == p.Id).Min(s => (decimal?)s.Price) == null)
                .ThenBy(p => services.Where(s => s.SpecialistProfileId == p.Id).Min(s => (decimal?)s.Price))
                .ThenBy(p => p.Id),
            SpecialistSort.PriceHigh => profiles
                .OrderBy(p => services.Where(s => s.SpecialistProfileId == p.Id).Min(s => (decimal?)s.Price) == null)
                .ThenByDescending(p => services.Where(s => s.SpecialistProfileId == p.Id).Min(s => (decimal?)s.Price))
                .ThenBy(p => p.Id),
            _ => profiles.OrderByDescending(p => p.PublishedAt).ThenBy(p => p.Id),
        };

        var rows = await ToRows(
                ordered.Skip(criteria.Page.Offset).Take(criteria.Page.PageSize), services, criteria.CallerUserId)
            .ToListAsync(cancellationToken);

        return new SpecialistRowPage(rows, total);
    }

    public async Task<SpecialistRowPage> ListSavedAsync(Guid userId, PageRequest page, CancellationToken cancellationToken)
    {
        var saved = from s in _db.SavedSpecialists.AsNoTracking()
                    join p in ListedProfiles() on s.SpecialistProfileId equals p.Id
                    where s.UserId == userId
                    select new { Saved = s, Profile = p };

        var total = await saved.CountAsync(cancellationToken);

        var profiles = saved
            .OrderByDescending(x => x.Saved.CreatedAt)
            .ThenByDescending(x => x.Saved.Id)
            .Skip(page.Offset)
            .Take(page.PageSize)
            .Select(x => x.Profile);

        var rows = await ToRows(profiles, CountedServices(tradeId: null), userId).ToListAsync(cancellationToken);

        return new SpecialistRowPage(rows, total);
    }

    private IQueryable<SpecialistProfileEntity> ListedProfiles() =>
        _db.SpecialistProfiles.AsNoTracking().Where(p => p.Status == SpecialistStatus.Live && !p.IsHidden);

    // A disabled catalog service, or one under a disabled trade, counts for neither filters nor prices.
    private IQueryable<SpecialistServiceEntity> CountedServices(Guid? tradeId)
    {
        var catalog = from c in _db.CatalogServices
                      join t in _db.Trades on c.TradeId equals t.Id
                      where c.IsEnabled && t.IsEnabled && (tradeId == null || c.TradeId == tradeId)
                      select c.Id;

        return _db.SpecialistServices.Where(s => catalog.Contains(s.CatalogServiceId));
    }

    private IQueryable<SpecialistCardRow> ToRows(
        IQueryable<SpecialistProfileEntity> profiles, IQueryable<SpecialistServiceEntity> services, Guid callerUserId) =>
        profiles.Select(p => new SpecialistCardRow(
            p.Id,
            p.UserId,
            p.CityId,
            p.Bio,
            (from selection in _db.SpecialistTrades
             join trade in _db.Trades on selection.TradeId equals trade.Id
             where selection.SpecialistProfileId == p.Id && trade.IsEnabled
             orderby trade.SortOrder, trade.Id
             select trade.Id).ToList(),
            services.Where(s => s.SpecialistProfileId == p.Id).Min(s => (decimal?)s.Price),
            _db.SavedSpecialists.Any(s => s.UserId == callerUserId && s.SpecialistProfileId == p.Id)));
}
