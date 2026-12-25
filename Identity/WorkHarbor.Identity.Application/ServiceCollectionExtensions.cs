using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WorkHarbor.Identity.Application.Accounts;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.Identity.Application.Users;

namespace WorkHarbor.Identity.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.SigningKey), "Jwt:SigningKey is required.")
            .Validate(o => string.IsNullOrEmpty(o.SigningKey) || Encoding.UTF8.GetByteCount(o.SigningKey) >= 32,
                "Jwt:SigningKey must be at least 32 bytes (256 bits) for HMAC-SHA256.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "Jwt:Issuer is required.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Audience is required.")
            .Validate(o => o.AccessTokenMinutes > 0, "Jwt:AccessTokenMinutes must be positive.")
            .ValidateOnStart();
        // Resolved value, so consumers stay free of the Options package.
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<JwtOptions>>().Value);

        services.AddOptions<OtpOptions>()
            .Bind(configuration.GetSection(OtpOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.HashKey), "Otp:HashKey is required.")
            .Validate(o => string.IsNullOrEmpty(o.HashKey) || Encoding.UTF8.GetByteCount(o.HashKey) >= 32,
                "Otp:HashKey must be at least 32 bytes (256 bits) for HMAC-SHA256.")
            .ValidateOnStart();
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<OtpOptions>>().Value);

        services.AddOptions<SessionOptions>()
            .Bind(configuration.GetSection(SessionOptions.SectionName))
            .Validate(o => o.RefreshTokenDays > 0, "Session:RefreshTokenDays must be positive.")
            .Validate(o => o.RotationReuseGraceSeconds >= 0, "Session:RotationReuseGraceSeconds must not be negative.")
            .Validate(o => o.MaxAccountsPerAuthCredential > 0, "Session:MaxAccountsPerAuthCredential must be positive.")
            .ValidateOnStart();
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<SessionOptions>>().Value);

        services.AddOptions<RateLimitingOptions>()
            .Bind(configuration.GetSection(RateLimitingOptions.SectionName))
            .Validate(o => o.OtpRequestPerIpLimit > 0, "RateLimiting:OtpRequestPerIpLimit must be positive.")
            .Validate(o => o.OtpVerifyPerIpLimit > 0, "RateLimiting:OtpVerifyPerIpLimit must be positive.")
            .Validate(o => o.ExternalSignInPerIpLimit > 0, "RateLimiting:ExternalSignInPerIpLimit must be positive.")
            .Validate(o => o.RefreshPerIpLimit > 0, "RateLimiting:RefreshPerIpLimit must be positive.")
            .Validate(o => o.IpWindowMinutes > 0, "RateLimiting:IpWindowMinutes must be positive.")
            .Validate(o => o.OtpRequestPerPhoneIntervalSeconds >= 0,
                "RateLimiting:OtpRequestPerPhoneIntervalSeconds must not be negative.")
            .Validate(o => o.OtpRequestPerPhonePerHour > 0, "RateLimiting:OtpRequestPerPhonePerHour must be positive.")
            .Validate(o => o.OtpRequestMaxSendsPerPhone > 0, "RateLimiting:OtpRequestMaxSendsPerPhone must be positive.")
            .Validate(o => o.OtpRequestBlockWindowHours > 0, "RateLimiting:OtpRequestBlockWindowHours must be positive.")
            .ValidateOnStart();
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<RateLimitingOptions>>().Value);

        services.AddScoped<OtpCodeHasher>();
        services.AddScoped<SessionIssuer>();
        services.AddScoped<SessionRevoker>();
        services.AddScoped<LiveSessionGuard>();
        services.AddScoped<SignInCompletionService>();
        services.AddScoped<PhoneSignInService>();
        services.AddScoped<ExternalSignInService>();
        services.AddScoped<RefreshSessionService>();
        services.AddScoped<SwitchAccountService>();
        services.AddScoped<LogoutService>();
        services.AddScoped<AccountService>();
        services.AddScoped<UserProfileService>();
        services.AddScoped<ExpiredSignInDataCleaner>();

        return services;
    }
}
