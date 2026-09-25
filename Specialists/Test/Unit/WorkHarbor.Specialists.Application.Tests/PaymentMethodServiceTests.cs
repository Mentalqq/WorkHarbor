using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Tests;

public class PaymentMethodServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly IPaymentMethodRepository _methods = ProfileServiceTestFactory.EmptyMethods();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly SpecialistProfileEntity _profile;
    private readonly PaymentMethodService _sut;

    public PaymentMethodServiceTests()
    {
        _profile = SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
        _profiles.FindByUserIdAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _methods.ListForUpdateAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([]);

        var profileService = ProfileServiceTestFactory.CreateReader(
            _profiles,
            Substitute.For<ISpecialistTradeRepository>(),
            Substitute.For<ISpecialistServiceRepository>(),
            ProfileServiceTestFactory.EmptyWindows(),
            _methods,
            _unitOfWork,
            _profile);
        _sut = new PaymentMethodService(_profiles, _methods, _unitOfWork, profileService);
    }

    [Fact]
    public async Task SetAsync_NewMethods_AddsThemAndSavesOnce()
    {
        var added = new List<SpecialistPaymentMethodEntity>();
        _methods.When(m => m.Add(Arg.Any<SpecialistPaymentMethodEntity>()))
            .Do(call => added.AddRange(call.Args().OfType<SpecialistPaymentMethodEntity>()));

        await _sut.SetAsync(_profile.UserId, [PaymentMethod.Cash, PaymentMethod.InApp], CancellationToken.None);

        Assert.Equal([PaymentMethod.Cash, PaymentMethod.InApp], added.Select(m => m.Method).Order());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_ReplacingTheSet_RemovesDroppedMethodsAndKeepsTheRest()
    {
        var keep = SpecialistPaymentMethodEntity.Create(_profile.Id, PaymentMethod.Cash);
        var drop = SpecialistPaymentMethodEntity.Create(_profile.Id, PaymentMethod.DirectTransfer);
        _methods.ListForUpdateAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([keep, drop]);

        await _sut.SetAsync(_profile.UserId, [PaymentMethod.Cash], CancellationToken.None);

        _methods.Received(1).Remove(drop);
        _methods.DidNotReceive().Remove(keep);
        _methods.DidNotReceive().Add(Arg.Any<SpecialistPaymentMethodEntity>());
    }

    [Fact]
    public async Task SetAsync_EmptySelection_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<InvalidPaymentMethodsException>(
            () => _sut.SetAsync(_profile.UserId, [], CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_RepeatedMethod_Throws()
    {
        await Assert.ThrowsAsync<InvalidPaymentMethodsException>(
            () => _sut.SetAsync(_profile.UserId, [PaymentMethod.Cash, PaymentMethod.Cash], CancellationToken.None));
    }

    [Fact]
    public async Task SetAsync_UndefinedMethod_Throws()
    {
        await Assert.ThrowsAsync<InvalidPaymentMethodsException>(
            () => _sut.SetAsync(_profile.UserId, [(PaymentMethod)99], CancellationToken.None));
    }

    [Fact]
    public async Task SetAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.SetAsync(Guid.CreateVersion7(), [PaymentMethod.Cash], CancellationToken.None));
    }
}
