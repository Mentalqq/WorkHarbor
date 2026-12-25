namespace WorkHarbor.Identity.Application.Otp;

public interface IPhoneOtpSender
{
    Task SendAsync(string phone, string code, CancellationToken cancellationToken);
}
