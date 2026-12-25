namespace WorkHarbor.Identity.Api.Auth;

public sealed record VerifyOtpRequest(string Phone, string Code);
