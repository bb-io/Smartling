using Newtonsoft.Json;

namespace Apps.Smartling.Models.Dtos.Fields;

public class CustomFieldDto
{
    [JsonProperty("fieldUid")]
    public string FieldUid { get; set; } = string.Empty;

    [JsonProperty("fieldName")]
    public string FieldName { get; set; } = string.Empty;
}