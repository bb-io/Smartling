using Apps.Smartling.Actions;
using Apps.Smartling.Models.Identifiers;
using Apps.Smartling.Models.Requests.Strings;
using Blackbird.Applications.Sdk.Common.Invocation;
using Tests.Smartling.Base;

namespace Tests.Smartling;

[TestClass]
public class StringTests : TestBaseMultipleConnections
{
    [TestMethod, ContextDataSource]
    public async Task AddStringToJob_ReturnsStringId(InvocationContext context)
    {
        // Arrange
        var project = new ProjectIdentifier { ProjectId = "2f5078602" };
        var action = new StringActions(context);
        var job = new JobIdentifier { TranslationJobUid = "kg5rksj5yw1v" };
        var stringIdentifier = new StringIdentifier { Hashcode = "ae38f831f3810404a67e4ecefb9ccdcd" };
        var locale = new TargetLocalesIdentifier { };
        var input = new AddStringToJobRequest { MoveEnabled = true };

        // Act
        var response = await action.AddStringToJob(project, job, stringIdentifier, locale, input);

        // Assert
        Assert.IsNotNull(response);
    }
}