using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Payments;

public sealed class PaymentMethodService
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly IPaymentMethodRepository _methods;
    private readonly ISpecialistsUnitOfWork _unitOfWork;
    private readonly SpecialistProfileReader _reader;

    public PaymentMethodService(
        ISpecialistProfileRepository profiles,
        IPaymentMethodRepository methods,
        ISpecialistsUnitOfWork unitOfWork,
        SpecialistProfileReader reader)
    {
        _profiles = profiles;
        _methods = methods;
        _unitOfWork = unitOfWork;
        _reader = reader;
    }

    public async Task<SpecialistProfile> SetAsync(
        Guid userId, IReadOnlyCollection<PaymentMethod> methods, CancellationToken cancellationToken)
    {
        var wanted = methods.ToHashSet();
        if (wanted.Count == 0)
            throw new InvalidPaymentMethodsException("Pick at least one payment method.");
        if (wanted.Count != methods.Count)
            throw new InvalidPaymentMethodsException("Payment methods must not repeat.");
        if (!wanted.All(method => Enum.IsDefined(method)))
            throw new InvalidPaymentMethodsException("Unknown payment method.");

        var profile = await _profiles.FindByUserIdAsync(userId, cancellationToken)
            ?? throw new SpecialistProfileNotFoundException();

        var current = await _methods.ListForUpdateAsync(profile.Id, cancellationToken);
        foreach (var method in current.Where(method => !wanted.Contains(method.Method)))
            _methods.Remove(method);

        var kept = current.Select(method => method.Method).ToHashSet();
        foreach (var method in wanted.Where(method => !kept.Contains(method)))
            _methods.Add(SpecialistPaymentMethodEntity.Create(profile.Id, method));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.GetAsync(userId, cancellationToken);
    }
}
