using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;

namespace Ghtk.Authorization;

public class XClientSourceAuthenticationOptions : AuthenticationSchemeOptions
{
    public Func<string, SecurityToken?, ClaimsPrincipal?, bool> ClientValidator { get; set; } = (clientSource, token, principal) => false;
    public string SecretKey { get; set; } = string.Empty;
}