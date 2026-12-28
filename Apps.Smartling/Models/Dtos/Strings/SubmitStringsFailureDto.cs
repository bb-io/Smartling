using Newtonsoft.Json;

namespace Apps.Smartling.Models.Dtos.Strings;

public class SubmitStringsFailureDto
{
    [JsonProperty("localeId")]
    public string LocaleId { get; set; } = string.Empty;

    [JsonProperty("hashcode")]
    public string Hashcode { get; set; } = string.Empty;

    [JsonProperty("reason")]
    public string Reason { get; set; } = string.Empty;
}