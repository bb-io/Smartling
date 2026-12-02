using Apps.Smartling.Constants;
using Apps.Smartling.Models.Dtos;
using Apps.Smartling.Models.Responses;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Utils.Extensions.Sdk;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;

namespace Apps.Smartling.Authenticators;

public class AccessTokenAuthenticator(IEnumerable<AuthenticationCredentialsProvider> creds) : IAuthenticator
{
    private string? _cachedToken;
    private DateTime? _tokenExpiresAt;
    
    public async ValueTask Authenticate(IRestClient client, RestRequest request)
    {
        if (_tokenExpiresAt is null || _tokenExpiresAt <= DateTime.UtcNow.AddSeconds(30))
            await RefreshToken();

        request.AddOrUpdateHeader("Authorization", $"Bearer {_cachedToken}");
    }

    private async Task RefreshToken()
    {
        var authRequest = new RestRequest("/auth-api/v2/authenticate", Method.Post)
            .AddJsonBody(new
            {
                userIdentifier = creds.Get(CredsNames.UserIdentifier).Value,
                userSecret = creds.Get(CredsNames.UserSecret).Value
            });

        using var authClient = new RestClient(new Uri(Urls.ApiUrl));
        var response = await authClient.ExecuteAsync(authRequest);

        string errorPart = $"Failed to authorize ({(int)response.StatusCode}).";
        if (!response.IsSuccessful)
            throw new PluginApplicationException($"{errorPart} {response.Content ?? response.ErrorMessage}");

        if (string.IsNullOrWhiteSpace(response.Content))
            throw new PluginApplicationException($"{errorPart} Empty response received. {response.ErrorMessage}".TrimEnd());

        var tokenData = JsonConvert.DeserializeObject<ResponseWrapper<AccessTokenDto>>(response.Content)?.Response.Data ?? 
                        throw new PluginApplicationException($"{errorPart} Couldn't deserialize auth response. Raw: {response.Content}");

        _cachedToken = tokenData.AccessToken;
        _tokenExpiresAt = DateTime.UtcNow.AddSeconds(tokenData.ExpiresIn);
    }
}