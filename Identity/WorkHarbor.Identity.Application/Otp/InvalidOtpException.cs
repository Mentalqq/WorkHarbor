namespace WorkHarbor.Identity.Application.Otp;

// One generic message for wrong / expired / consumed / locked-out codes so a caller learns nothing about which.
public sealed class InvalidOtpException() : Exception("The verification code is invalid or has expired.");
