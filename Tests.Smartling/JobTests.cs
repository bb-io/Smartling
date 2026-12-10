using Tests.Smartling.Base;
using Apps.Smartling.Actions;
using Apps.Smartling.Models.Identifiers;
using Apps.Smartling.Models.Requests;
using Apps.Smartling.Models.Requests.Jobs;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Tests.Smartling;

[TestClass]
public class JobTests : TestBaseMultipleConnections
{
    [TestMethod, ContextDataSource]
    public async Task CreateJob_ReturnsCreatedJob(InvocationContext context)
    {
        // Arrange
        var project = new ProjectIdentifier { ProjectId = "2f5078602" };
        var action = new JobActions(context);
        var job = new CreateJobRequest
        {
            JobName = "test custom fields",
            CallbackUrl = "https://webhook.site/926b8a8a-785e-4fa1-acd9-9c59267b6b78"
        };
        var locale = new TargetLocalesIdentifier { TargetLocaleIds = ["fr-CA" ] };
        var customFields = new CustomFieldsOptionalRequest
        {
            CustomFieldUids = ["be3likzn7ii3"],
            CustomFieldValues = ["test 1"]
        };

        // Act
        var response = await action.CreateJob(project, job, locale, customFields);

        // Assert
        PrintResult(response);
        Assert.IsNotNull(response);
    }
    
    [TestMethod, ContextDataSource]
    public async Task UpdateJob_ReturnsUpdatedJob(InvocationContext context)
    {
        // Arrange
        var project = new ProjectIdentifier { ProjectId = "2f5078602" };
        var action = new JobActions(context);
        var job = new JobIdentifier { TranslationJobUid = "ojmc4ortwo0t" };
        var input = new UpdateJobRequest { };
        var customFields = new CustomFieldsOptionalRequest
        {
            CustomFieldUids = ["be3likzn7ii3"],
            CustomFieldValues = ["test 2"]
        };

        // Act
        var response = await action.UpdateJob(project, job, input, customFields);

        // Assert
        PrintResult(response);
        Assert.IsNotNull(response);
    }

    [TestMethod, ContextDataSource]
    public async Task GetJob_IsSuccess(InvocationContext context)
    {
        // Arrange
        var project = new ProjectIdentifier { ProjectId = "2f5078602" };
        var action = new JobActions(context);
        var job = new JobIdentifier { TranslationJobUid = "ojmc4ortwo0t" };

        // Act
        var response = await action.GetJob(project, job);

        // Assert
        PrintResult(response);
        Assert.IsNotNull(response);
    }

    [TestMethod, ContextDataSource]
    public async Task GetJobWordCount_IsSuccess(InvocationContext context)
    {
        // Arrange
        var action = new JobActions(context);
        var job = new JobIdentifier { TranslationJobUid = "1wkts2yawnua" };

        // Act
        var response = await action.GetJobWordCount(job, new GetJobWordCountRequest
        {
            WorkflowStepTypes = ["Translation"]
        });

        // Assert
        PrintResult(response);
        Assert.IsNotNull(response);
    }

    [TestMethod, ContextDataSource]
    public async Task GetJobProgress_ReturnsWorkflowInformation(InvocationContext context)
    {
        // Arrange
        var action = new JobActions(context);
        var project = new ProjectIdentifier {};
        var job = new JobIdentifier { TranslationJobUid = "ejo6giz9xlil" };
        var targetLocale = new TargetLocaleOptionalIdentifier {  };

        // Act
        var response = await action.GetJobProgress(project, job, targetLocale);

        // Assert
        PrintResult(response);
        var contentProgress = string.IsNullOrEmpty(targetLocale.TargetLocaleId)
            ? response.ContentProgressReport.First()
            : response.ContentProgressReport.Single(x => x.TargetLocaleId == targetLocale.TargetLocaleId);
        Assert.IsNotNull(contentProgress.WorkflowProgressReportList);

        var workflowProgress = contentProgress.WorkflowProgressReportList.First();
        Assert.IsFalse(string.IsNullOrWhiteSpace(workflowProgress.WorkflowName));
        Assert.IsFalse(string.IsNullOrWhiteSpace(workflowProgress.WorkflowUid));
        Assert.IsNotNull(workflowProgress.WorkflowStepSummaryReport);
        Assert.IsTrue(workflowProgress.WorkflowStepSummaryReport.All(x =>
            !string.IsNullOrWhiteSpace(x.WorkflowStepUid) &&
            !string.IsNullOrWhiteSpace(x.WorkflowStepName) &&
            !string.IsNullOrWhiteSpace(x.WorkflowStepType)));

        Assert.IsNotNull(response.WorkflowProgressReports);
        var flattenedWorkflowProgress = response.WorkflowProgressReports.Single(x =>
            x.TargetLocaleId == contentProgress.TargetLocaleId &&
            x.WorkflowUid == workflowProgress.WorkflowUid);
        Assert.AreEqual(contentProgress.TargetLocaleDescription, flattenedWorkflowProgress.TargetLocaleDescription);
        Assert.AreEqual(workflowProgress.WorkflowName, flattenedWorkflowProgress.WorkflowName);
        Assert.IsFalse(string.IsNullOrWhiteSpace(flattenedWorkflowProgress.WorkflowUid));
    }

    [TestMethod, ContextDataSource]
    public async Task SearchJobs_ReturnsJobs(InvocationContext context)
    {
        // Arrange
        var action = new JobActions(context);
        var projectId = new ProjectIdentifier { ProjectId = "2f5078602" };
        var request = new SearchJobsRequest 
        { 
            
        };

        // Act
        var response = await action.SearchJobs(projectId, request);

        // Assert
        PrintResult(response);
        Assert.IsNotNull(response);
    }

    [TestMethod, ContextDataSource]
    public async Task ListStringsInJob_ReturnsJobs(InvocationContext context)
    {
        // Arrange
        var action = new StringActions(context);
        var projectId = new ProjectIdentifier { ProjectId = "2f5078602" };
        var jobId = new JobIdentifier { TranslationJobUid = "oetero5fwz2f" };
        var request = new ListStringsRequest
        {

        };

        // Act
        var response = await action.ListStringsInJob(projectId, jobId, request);

        // Assert
        PrintResult(response);
        Assert.IsNotNull(response);
    }

    [TestMethod, ContextDataSource]
    public async Task FindJobByHashcode_ReturnsJobs(InvocationContext context)
    {
        // Arrange
        var action = new JobActions(context);
        var projectId = new ProjectIdentifier { ProjectId = "2f5078602" };
        var request = new FindJobByHashcodeRequest
        {
            Hashcode = "a1b1eb40cc661e3a65d992b18c33a359"
        };

        // Act
        var response = await action.FindJobByHashcode(projectId, request);

        // Assert
        PrintResult(response);
        Assert.IsNotNull(response);
    }
}
