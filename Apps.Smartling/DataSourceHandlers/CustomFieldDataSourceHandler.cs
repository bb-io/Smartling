using Apps.Smartling.Models.Dtos;
using Apps.Smartling.Models.Dtos.Fields;
using Apps.Smartling.Models.Identifiers;
using Apps.Smartling.Models.Responses;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Smartling.DataSourceHandlers;

public class CustomFieldDataSourceHandler(InvocationContext invocationContext, [ActionParameter] ProjectIdentifier projectIdentifier) 
    : SmartlingInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        string projectId = await GetProjectId(projectIdentifier.ProjectId);

        var request = new RestRequest($"/jobs-api/v3/projects/{projectId}/custom-fields").AddQueryParameter("enabledOnly", true);
        var response = await Client.ExecuteWithErrorHandling<ResponseWrapper<ItemsWrapper<CustomFieldDto>>>(request);

        return response.Response.Data.Items
            .Where(x => 
                string.IsNullOrWhiteSpace(context.SearchString) || 
                x.FieldName.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase))
            .Select(x => new DataSourceItem(x.FieldUid, x.FieldName));
    }
}