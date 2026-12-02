using Newtonsoft.Json;

namespace Apps.Smartling.Models.Dtos;

public class AccessTokenDto
{
    [JsonProperty("accessToken")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonProperty("expiresIn")]
    public int ExpiresIn { get; set; }
}