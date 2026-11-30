using Microsoft.AspNetCore.Authentication;

namespace Ghtk.Authorization;

public class XClientSourceAuthenticationOptions : AuthenticationSchemeOptions
{
    public Func<string?, bool> ClientSourceValidator { get; set; } = (clientSource) => false;
}