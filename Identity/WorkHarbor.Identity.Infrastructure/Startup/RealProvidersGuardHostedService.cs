using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Otp;

namespace WorkHarbor.Identity.Infrastructure.Startup;

// The OTP sender and external validator have Development-only LocalTest implementations; without a real registration
// outside Development the host must refuse to start instead of failing on the first sign-in.
public sealed class RealProvidersGuardHostedService : IHostedService
{
    private static readonly Type[] RequiredProviders = [typeof(IPhoneOtpSender), typeof(IExternalIdentityValidator)];

    private readonly IServiceProviderIsService _registrations;

    public RealProvidersGuardHostedService(IServiceProviderIsService registrations)
    {
        _registrations = registrations;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var missing = RequiredProviders.Where(type => !_registrations.IsService(type)).Select(type => type.Name).ToList();
        if (missing.Count > 0)
            throw new InvalidOperationException(
                $"Identity providers not registered: {string.Join(", ", missing)}. LocalTest providers exist only in Development.");

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
