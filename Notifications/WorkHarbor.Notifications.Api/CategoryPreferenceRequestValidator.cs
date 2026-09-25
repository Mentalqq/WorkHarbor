using FluentValidation;
using WorkHarbor.Notifications.Domain.Enums;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Notifications.Api;

public sealed class CategoryPreferenceRequestValidator : AbstractValidator<CategoryPreferenceRequest>
{
    public CategoryPreferenceRequestValidator()
    {
        RuleFor(x => x.Category).NotEmpty()
            .Must(value => EnumWireFormat.TryParse<NotificationCategory>(value, out _))
            .WithMessage("Category must be \"newjobrequests\", \"messages\", \"bookingupdates\" or \"promotions\".");
        RuleFor(x => x.Push).NotNull();
        RuleFor(x => x.Sound).NotNull();
    }
}
