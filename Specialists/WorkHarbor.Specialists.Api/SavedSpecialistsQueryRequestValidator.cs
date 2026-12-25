using FluentValidation;

namespace WorkHarbor.Specialists.Api;

public sealed class SavedSpecialistsQueryRequestValidator : AbstractValidator<SavedSpecialistsQueryRequest>
{
    public SavedSpecialistsQueryRequestValidator()
    {
        this.ValidPaging(x => x.Page, x => x.PageSize);
    }
}
