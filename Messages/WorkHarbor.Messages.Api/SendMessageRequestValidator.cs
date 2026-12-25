using FluentValidation;
using WorkHarbor.Messages.Domain.Entities;

namespace WorkHarbor.Messages.Api;

public sealed class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(x => x.ClientMessageId).NotEmpty();
        RuleFor(x => x.Body)
            .Must(body => body?.Trim().Length is > 0 and <= MessageEntity.MaxBodyLength)
            .WithMessage($"A message has 1 to {MessageEntity.MaxBodyLength} characters.");
    }
}
