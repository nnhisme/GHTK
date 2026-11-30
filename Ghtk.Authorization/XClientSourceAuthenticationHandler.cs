using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Ghtk.Authorization;

public class XClientSourceAuthenticationHandler : AuthenticationHandler<XClientSourceAuthenticationOptions>
{
    public XClientSourceAuthenticationHandler(
        IOptionsMonitor<XClientSourceAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock)
        : base(options, logger, encoder, clock)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var xClientSourceHeader = Request.Headers["X-Client-Source"];
        if (xClientSourceHeader.Count == 0)
        {
            return Task.FromResult(
                AuthenticateResult.NoResult());
        }

        if (xClientSourceHeader.Count != 1)
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Multiple X-Client-Source values found"));
        }

        var clientSourceValue = xClientSourceHeader.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(clientSourceValue))
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Missing X-Client-Source header"));
        }

        if (!Options.ClientSourceValidator(clientSourceValue))
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Invalid X-Client-Source header"));
        }

        var identity = new ClaimsIdentity(Scheme.Name);
        identity.AddClaim(new Claim(ClaimTypes.Name, clientSourceValue));
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
