using Newtonsoft.Json;

namespace Apps.Smartling.Models.Dtos.Strings;

public class SubmitStringsResultDto
{
    [JsonProperty("successCount")]
    public int SuccessCount { get; set; }
    
    [JsonProperty("failures")]
    public List<SubmitStringsFailureDto>? Failures { get; set; }
}