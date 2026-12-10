using Apps.Smartling.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Smartling.Models.Requests;

public class CustomFieldsOptionalRequest
{
    [Display("Custom field IDs"), DataSource(typeof(CustomFieldDataSourceHandler))]
    public List<string>? CustomFieldUids { get; set; }

    [Display("Custom field values", Description = "Corresponds to the 'Field IDs' input")]
    public List<string>? CustomFieldValues { get; set; }

    public IEnumerable<object>? ToPayload()
    {
        if (CustomFieldUids is null or { Count: 0 })
            return null;
        
        if (CustomFieldUids.Count != CustomFieldValues?.Count)
            throw new PluginMisconfigurationException("Custom field IDs and values must have the same length.");

        return CustomFieldUids.Zip(CustomFieldValues, (uid, value) => new { fieldUid = uid, fieldValue = value });
    }
}