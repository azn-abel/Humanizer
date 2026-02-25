using PublicApiGenerator;

/// <summary>
/// A test class for approving the public API of the application.
/// </summary>
public class PublicApiApprovalTest
{
    /// <summary>
    /// Approves the public API by generating it and verifying against the expected output.
    /// </summary>
    /// <returns>A task representing the asynchronous operation of the approval process.</returns>
    [Fact]
    public Task Approve_Public_Api()
    {
        var publicApi = typeof(StringHumanizeExtensions).Assembly.GeneratePublicApi();

        return Verify(publicApi)
            .ScrubLinesContaining("CommitHash", "RepositoryUrl", "InternalsVisibleTo", "CloudBuildNumber")
            .UniqueForTargetFrameworkAndVersion();
    }
}