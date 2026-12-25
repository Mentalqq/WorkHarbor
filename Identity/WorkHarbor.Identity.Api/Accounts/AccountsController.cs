using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Identity.Api.Auth;
using WorkHarbor.Identity.Application.Accounts;

namespace WorkHarbor.Identity.Api.Accounts;

[ApiController]
[Authorize]
[Route("api/accounts")]
public sealed class AccountsController : ControllerBase
{
    private readonly AccountService _accounts;

    public AccountsController(AccountService accounts)
    {
        _accounts = accounts;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> List(CancellationToken cancellationToken)
    {
        if (User.GetSessionIdentity() is not { } identity)
            return Unauthorized();

        var accounts = await _accounts.ListAsync(identity.AuthCredentialId, cancellationToken);
        return accounts.Select(AccountResponse.From).ToList();
    }

    // No Location header: an account has no resource URL of its own.
    [HttpPost]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<SessionResponse>> Add(CancellationToken cancellationToken)
    {
        if (User.GetSessionIdentity() is not { } identity)
            return Unauthorized();

        var session = await _accounts.AddAsync(identity.UserId, identity.SessionId, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, SessionResponse.From(session));
    }
}
