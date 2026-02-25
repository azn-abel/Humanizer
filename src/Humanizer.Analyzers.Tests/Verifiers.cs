using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.CodeFixes;

namespace Humanizer.Analyzers.Tests;

/// <summary>
/// A static class that provides methods to verify C# code fixes and analyzers.
/// </summary>
/// <typeparam name="TAnalyzer">The type of the diagnostic analyzer.</typeparam>
/// <typeparam name="TCodeFix">The type of the code fix provider.</typeparam>
public static class CSharpCodeFixVerifier<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    /// <summary>
    /// Gets a <see cref="DiagnosticResult"/> for the specified diagnostic ID.
    /// </summary>
    /// <param name="diagnosticId">The ID of the diagnostic.</param>
    /// <returns>A <see cref="DiagnosticResult"/> for the specified diagnostic ID.</returns>
    public static DiagnosticResult Diagnostic(string diagnosticId)
        => CSharpCodeFixVerifier<TAnalyzer, TCodeFix, DefaultVerifier>.Diagnostic(diagnosticId);

    /// <summary>
    /// Verifies the analyzer asynchronously with the provided source code and expected diagnostic results.
    /// </summary>
    /// <param name="source">The source code to analyze.</param>
    /// <param name="expected">The expected diagnostic results.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task VerifyAnalyzerAsync(string source, params DiagnosticResult[] expected)
    {
        var test = new CSharpAnalyzerTest<TAnalyzer, DefaultVerifier>
        {
            TestCode = source,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.AdditionalReferences.Add(typeof(Humanizer.ByteSize).Assembly);
        test.ExpectedDiagnostics.AddRange(expected);
        await test.RunAsync();
    }

    /// <summary>
    /// Verifies the code fix asynchronously with the provided source code and fixed source code.
    /// </summary>
    /// <param name="source">The source code to fix.</param>
    /// <param name="fixedSource">The expected fixed source code.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task VerifyCodeFixAsync(string source, string fixedSource)
    {
        await VerifyCodeFixAsync(source, DiagnosticResult.EmptyDiagnosticResults, fixedSource);
    }

    /// <summary>
    /// Verifies the code fix asynchronously with the provided source code, expected diagnostic result, and fixed source code.
    /// </summary>
    /// <param name="source">The source code to fix.</param>
    /// <param name="expected">The expected diagnostic result.</param>
    /// <param name="fixedSource">The expected fixed source code.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task VerifyCodeFixAsync(string source, DiagnosticResult expected, string fixedSource)
    {
        await VerifyCodeFixAsync(source, new[] { expected }, fixedSource);
    }

    /// <summary>
    /// Verifies the code fix asynchronously with the provided source code, expected diagnostic results, and fixed source code.
    /// </summary>
    /// <param name="source">The source code to fix.</param>
    /// <param name="expected">The expected diagnostic results.</param>
    /// <param name="fixedSource">The expected fixed source code.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task VerifyCodeFixAsync(string source, DiagnosticResult[] expected, string fixedSource)
    {
        var test = new CSharpCodeFixTest<TAnalyzer, TCodeFix, DefaultVerifier>
        {
            TestCode = source,
            FixedCode = fixedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.AdditionalReferences.Add(typeof(Humanizer.ByteSize).Assembly);
        test.FixedState.AdditionalReferences.Add(typeof(Humanizer.ByteSize).Assembly);
        test.ExpectedDiagnostics.AddRange(expected);
        await test.RunAsync();
    }
}