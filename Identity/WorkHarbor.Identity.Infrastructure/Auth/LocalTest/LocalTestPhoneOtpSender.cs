using Microsoft.Extensions.Logging;
using WorkHarbor.Identity.Application.Otp;

namespace WorkHarbor.Identity.Infrastructure.Auth.LocalTest;

// Development only: writes the plaintext code to the log in place of an SMS gateway.
public sealed partial class LocalTestPhoneOtpSender : IPhoneOtpSender
{
    private readonly ILogger<LocalTestPhoneOtpSender> _logger;

    public LocalTestPhoneOtpSender(ILogger<LocalTestPhoneOtpSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string phone, string code, CancellationToken cancellationToken)
    {
        LogDevCode(_logger, phone, code);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "DEV OTP for {Phone}: {Code}")]
    private static partial void LogDevCode(ILogger logger, string phone, string code);
}
