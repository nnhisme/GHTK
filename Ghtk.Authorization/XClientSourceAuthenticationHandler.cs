using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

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
        var token = Request.Headers["Token"];
        if (xClientSourceHeader.Count != 1 || token.Count != 1)
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Multiple X-Client-Source values found"));
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Missing Token header"));
        }

        var clientSourceValue = xClientSourceHeader.FirstOrDefault();
        var tokenValue = token.FirstOrDefault();



        if (clientSourceValue == null || tokenValue == null)
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Invalid X-Client-Source or Token header"));
        }

        if (VerifyClient(clientSourceValue, tokenValue, out ClaimsPrincipal? principal))
        {
            // var identity = new ClaimsIdentity(Scheme.Name);
            // identity.AddClaim(new Claim(ClaimTypes.Name, clientSourceValue));
            // var principal = new ClaimsPrincipal(identity);
            ((ClaimsIdentity)principal!.Identity!).AddClaim(new Claim("PartnerId", clientSourceValue));
            var ticket = new AuthenticationTicket(principal!, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
        else
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Invalid X-Client-Source header"));
        }
    }

    private bool Validate(string tokenValue, out SecurityToken? token, out ClaimsPrincipal? principal)
    {
        var handler = new JwtSecurityTokenHandler();
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Options.SecretKey))
        };

        try
        {
            principal = handler.ValidateToken(tokenValue, tokenValidationParameters, out token);
        }
        catch (Exception)
        {
            token = null;
            principal = null;
            return false;
        }

        return true;
    }

    private bool VerifyClient(string clientSourceValue, string tokenValue, out ClaimsPrincipal? principal)
    {
        if (!Validate(tokenValue, out SecurityToken? token, out principal))
        {
            return false;
        }

        if (principal == null || principal.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        var sub = (token as JwtSecurityToken)!.Subject;
        if (clientSourceValue != sub)
        {
            return false;
        }

        if (!Options.ClientValidator(clientSourceValue, token, principal))
        {
            return false;
        }

        return true;
    }
}
