using Microsoft.AspNetCore.Authentication;

namespace Ghtk.Authorization;

public static class XClientSourceAuthenticationHandlerExtensions
{
    public static AuthenticationBuilder AddXClientSourceAuthentication(this AuthenticationBuilder builder, Action<XClientSourceAuthenticationOptions> configureOptions)
    {
        return builder.AddScheme<XClientSourceAuthenticationOptions, XClientSourceAuthenticationHandler>("XClientSource", configureOptions);
    }
}