using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorkHarbor.Identity.Application.Auth;

namespace WorkHarbor.Identity.Api.Auth;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly PhoneSignInService _phoneSignIn;
    private readonly ExternalSignInService _externalSignIn;
    private readonly RefreshSessionService _refreshSession;
    private readonly SwitchAccountService _switchAccount;
    private readonly LogoutService _logout;

    public AuthController(
        PhoneSignInService phoneSignIn,
        ExternalSignInService externalSignIn,
        RefreshSessionService refreshSession,
        SwitchAccountService switchAccount,
        LogoutService logout)
    {
        _phoneSignIn = phoneSignIn;
        _externalSignIn = externalSignIn;
        _refreshSession = refreshSession;
        _switchAccount = switchAccount;
        _logout = logout;
    }

    [HttpPost("phone/otp")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.OtpRequest)]
    public async Task<IActionResult> RequestOtp(RequestOtpRequest request, CancellationToken cancellationToken)
    {
        await _phoneSignIn.RequestOtpAsync(request.Phone, cancellationToken);
        return NoContent();
    }

    [HttpPost("phone/verify")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.OtpVerify)]
    public async Task<ActionResult<SessionResponse>> VerifyOtp(VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var session = await _phoneSignIn.VerifyOtpAsync(request.Phone, request.Code, cancellationToken);
        return SessionResponse.From(session);
    }

    [HttpPost("external")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.ExternalSignIn)]
    public async Task<ActionResult<SessionResponse>> ExternalSignIn(
        ExternalSignInRequest request, CancellationToken cancellationToken)
    {
        // ValidationActionFilter has already rejected an unknown provider, so the parse always succeeds here.
        if (!WireFormat.TryParseExternalProvider(request.Provider, out var provider))
            throw new InvalidOperationException("Validation let an unknown provider through.");

        var session = await _externalSignIn.SignInAsync(provider, request.IdToken, cancellationToken);
        return SessionResponse.From(session);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Refresh)]
    public async Task<ActionResult<SessionResponse>> Refresh(RefreshRequest request, CancellationToken cancellationToken)
    {
        var session = await _refreshSession.RefreshAsync(request.RefreshToken, cancellationToken);
        return SessionResponse.From(session);
    }

    [HttpPost("switch")]
    [Authorize]
    public async Task<ActionResult<SessionResponse>> Switch(SwitchAccountRequest request, CancellationToken cancellationToken)
    {
        if (User.GetSessionIdentity() is not { } identity)
            return Unauthorized();

        var session = await _switchAccount.SwitchAsync(identity.SessionId, identity.AuthCredentialId, request.UserId, cancellationToken);
        return SessionResponse.From(session);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        if (User.GetSessionIdentity() is not { } identity)
            return Unauthorized();

        await _logout.LogoutAsync(identity.SessionId, cancellationToken);
        return NoContent();
    }
}
