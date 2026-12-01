using ClientAuthentication;

namespace Ghtk.Api.AuthenticationHandler;

public class RemoteAuthenticationHandler : IClientSourceAuthenticationHandler
{
    private static HttpClient _httpClient = new HttpClient();

    private readonly string _remoteAuthenticationServiceUrl;

    public RemoteAuthenticationHandler(string remoteAuthenticationServiceUrl)
    {
        _remoteAuthenticationServiceUrl = remoteAuthenticationServiceUrl;
    }

    public bool Validate(string clientSource)
    {
        if (string.IsNullOrEmpty(clientSource))
        {
            return false;
        }

        var requestUrl = $"{_remoteAuthenticationServiceUrl}/api/ClientSource/{clientSource}";
        var response = _httpClient.GetAsync(requestUrl).Result;

        if (response.IsSuccessStatusCode)
        {
            var result = response.Content.ReadAsStringAsync().Result;
            return result.Contains("Client source is valid.");
        }
        else
        {
            return false;
        }
    }
}