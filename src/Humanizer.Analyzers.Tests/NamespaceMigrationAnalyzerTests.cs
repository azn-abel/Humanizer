using Xunit;
using VerifyCS = Humanizer.Analyzers.Tests.CSharpCodeFixVerifier<
    Humanizer.Analyzers.NamespaceMigrationAnalyzer,
    Humanizer.Analyzers.NamespaceMigrationCodeFixProvider>;

namespace Humanizer.Analyzers.Tests;

/// <summary>
/// Contains unit tests for the <see cref="NamespaceMigrationAnalyzer"/>.
/// </summary>
public class NamespaceMigrationAnalyzerTests
{
    /// <summary>
    /// Tests that no diagnostic is reported for empty code.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task EmptyCode_NoDiagnostic()
    {
        var test = "";
        await VerifyCS.VerifyAnalyzerAsync(test);
    }

    /// <summary>
    /// Tests that no diagnostic is reported when using the Humanizer namespace.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task UsingHumanizer_NoDiagnostic()
    {
        var test = @"
using Humanizer;

class TestClass { }
";
        await VerifyCS.VerifyAnalyzerAsync(test);
    }

    /// <summary>
    /// Tests that a diagnostic is reported when using the Humanizer.Bytes namespace.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task UsingHumanizerBytes_Diagnostic()
    {
        var test = @"
using {|#0:Humanizer.Bytes|};

class TestClass { }
";
        await VerifyCS.VerifyAnalyzerAsync(test,
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("Humanizer.Bytes"));
    }

    /// <summary>
    /// Tests that a diagnostic is reported when using the Humanizer.Localisation namespace.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task UsingHumanizerLocalisation_Diagnostic()
    {
        var test = @"
using {|#0:Humanizer.Localisation|};

class TestClass { }
";
        await VerifyCS.VerifyAnalyzerAsync(test,
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("Humanizer.Localisation"));
    }

    /// <summary>
    /// Tests that a diagnostic is reported when using the Humanizer.Localisation.Formatters namespace.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task UsingHumanizerLocalisationFormatters_Diagnostic()
    {
        var test = @"
using {|#0:Humanizer.Localisation.Formatters|};

class TestClass { }
";
        await VerifyCS.VerifyAnalyzerAsync(test,
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("Humanizer.Localisation.Formatters"));
    }

    /// <summary>
    /// Tests that a diagnostic is reported when using the Humanizer.Configuration namespace.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task UsingHumanizerConfiguration_Diagnostic()
    {
        var test = @"
using {|#0:Humanizer.Configuration|};

class TestClass { }
";
        await VerifyCS.VerifyAnalyzerAsync(test,
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("Humanizer.Configuration"));
    }

    /// <summary>
    /// Tests that a diagnostic is reported when using the Humanizer.Inflections namespace.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task UsingHumanizerInflections_Diagnostic()
    {
        var test = @"
using {|#0:Humanizer.Inflections|};

class TestClass { }
";
        await VerifyCS.VerifyAnalyzerAsync(test,
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("Humanizer.Inflections"));
    }

    /// <summary>
    /// Tests that multiple diagnostics are reported for multiple old usings.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task MultipleOldUsings_MultipleDiagnostics()
    {
        var test = @"
using {|#0:Humanizer.Bytes|};
using {|#1:Humanizer.Localisation|};
using {|#2:Humanizer.Configuration|};

class TestClass { }
";
        await VerifyCS.VerifyAnalyzerAsync(test,
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("Humanizer.Bytes"),
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(1)
                .WithArguments("Humanizer.Localisation"),
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(2)
                .WithArguments("Humanizer.Configuration"));
    }

    /// <summary>
    /// Tests that a diagnostic is reported for qualified name usage of Humanizer.Bytes.IFormatter.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task QualifiedNameUsage_Diagnostic()
    {
        var test = @"
namespace TestNamespace
{
    class TestClass 
    {
        void Method()
        {
            var typeName = typeof({|#0:Humanizer.Bytes.IFormatter|}).Name;
        }
    }
}
";
        await VerifyCS.VerifyAnalyzerAsync(test,
            VerifyCS.Diagnostic(NamespaceMigrationAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("Humanizer.Bytes"));
    }

}