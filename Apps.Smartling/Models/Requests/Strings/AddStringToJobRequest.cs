using Blackbird.Applications.Sdk.Common;

namespace Apps.Smartling.Models.Requests.Strings;

public class AddStringToJobRequest
{
    [Display("Move enabled", Description = "False by default")] 
    public bool? MoveEnabled { get; set; }
}