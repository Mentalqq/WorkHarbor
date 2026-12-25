using FluentValidation;
using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Api;

internal static class PagingRuleExtensions
{
    public static void ValidPaging<T>(this AbstractValidator<T> validator, Func<T, int?> page, Func<T, int?> pageSize)
    {
        validator.RuleFor(x => page(x)).GreaterThanOrEqualTo(1).OverridePropertyName("Page");
        validator.RuleFor(x => pageSize(x)).InclusiveBetween(1, PageRequest.MaxPageSize).OverridePropertyName("PageSize");
    }
}
