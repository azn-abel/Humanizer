using VerifyTests.DiffPlex;

/// <summary>
/// Provides initialization for the testing module.
/// </summary>
public static class ModuleInitializer
{
    /// <summary>
    /// Initializes the module by setting up the necessary configurations for verification.
    /// </summary>
    [ModuleInitializer]
    public static void Initialize()
    {
        VerifyDiffPlex.Initialize(OutputType.Compact);
        VerifierSettings.InitializePlugins();
    }
}