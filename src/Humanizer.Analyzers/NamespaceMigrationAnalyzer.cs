using System.Collections.Frozen;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Humanizer.Analyzers;

/// <summary>
/// Analyzes the usage of old Humanizer namespaces and reports diagnostics for their usage.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class NamespaceMigrationAnalyzer : DiagnosticAnalyzer
{
    /// <summary>
    /// The diagnostic ID for the analyzer.
    /// </summary>
    public const string DiagnosticId = "HUMANIZER001";

    /// <summary>
    /// The category of the diagnostic.
    /// </summary>
    private const string Category = "Usage";

    private static readonly LocalizableString Title = "Old Humanizer namespace usage";
    private static readonly LocalizableString MessageFormat = "The namespace '{0}' has been consolidated into 'Humanizer' in v3. Update your using directive.";
    private static readonly LocalizableString Description = "Humanizer v3 consolidates sub-namespaces into the root Humanizer namespace. This using directive should be updated to 'using Humanizer';.";

    /// <summary>
    /// The diagnostic rule for reporting old namespace usage.
    /// </summary>
    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        Title,
        MessageFormat,
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: Description);

    /// <summary>
    /// All the old namespaces that were consolidated in v3.
    /// Using FrozenSet for optimal lookup performance.
    /// </summary>
    private static readonly FrozenSet<string> OldNamespaces = FrozenSet.ToFrozenSet(
        [
            "Humanizer.Bytes",
            "Humanizer.Localisation",
            "Humanizer.Localisation.Formatters",
            "Humanizer.Localisation.NumberToWords",
            "Humanizer.DateTimeHumanizeStrategy",
            "Humanizer.Configuration",
            "Humanizer.Localisation.DateToOrdinalWords",
            "Humanizer.Localisation.Ordinalizers",
            "Humanizer.Inflections",
            "Humanizer.Localisation.CollectionFormatters",
            "Humanizer.Localisation.TimeToClockNotation"
        ],
        StringComparer.Ordinal);

    /// <summary>
    /// Gets the supported diagnostics for this analyzer.
    /// </summary>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    /// <summary>
    /// Initializes the analyzer by registering syntax node actions.
    /// </summary>
    /// <param name="context">The analysis context.</param>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeUsingDirective, SyntaxKind.UsingDirective);
        context.RegisterSyntaxNodeAction(AnalyzeQualifiedName, SyntaxKind.QualifiedName);
    }

    /// <summary>
    /// Analyzes a using directive for old namespace usage.
    /// </summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void AnalyzeUsingDirective(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not UsingDirectiveSyntax usingDirective)
            return;

        if (usingDirective.Name is null)
            return;

        var namespaceName = usingDirective.Name.ToString();

        if (OldNamespaces.Contains(namespaceName))
        {
            var diagnostic = Diagnostic.Create(Rule, usingDirective.Name.GetLocation(), namespaceName);
            context.ReportDiagnostic(diagnostic);
        }
    }

    /// <summary>
    /// Analyzes a qualified name for old namespace usage.
    /// </summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void AnalyzeQualifiedName(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not QualifiedNameSyntax qualifiedName)
            return;

        // Skip if this is part of a using directive (already handled above)
        // Check all ancestors, not just immediate parent, because nested qualified names
        // will have another qualified name as parent
        if (qualifiedName.Ancestors().OfType<UsingDirectiveSyntax>().Any())
            return;

        // Skip if this qualified name has a parent qualified name that also matches
        // We only want to report the outermost qualified name to avoid duplicate diagnostics
        if (qualifiedName.Parent is QualifiedNameSyntax parentQualified)
        {
            var parentName = parentQualified.ToString();
            if (HasMatchingNamespace(parentName))
                return;
        }

        var fullName = qualifiedName.ToString();

        // Check if any old namespace is used as a prefix
        var matchingNamespace = OldNamespaces.FirstOrDefault(ns => IsNamespaceMatch(fullName, ns));
        if (matchingNamespace != null)
        {
            var diagnostic = Diagnostic.Create(Rule, qualifiedName.GetLocation(), matchingNamespace);
            context.ReportDiagnostic(diagnostic);
        }
    }

    /// <summary>
    /// Checks if the full name matches the old namespace.
    /// </summary>
    /// <param name="fullName">The full namespace name.</param>
    /// <param name="oldNamespace">The old namespace to match against.</param>
    /// <returns>True if there is a match; otherwise, false.</returns>
    private static bool IsNamespaceMatch(ReadOnlySpan<char> fullName, ReadOnlySpan<char> oldNamespace)
    {
        // Exact match
        if (fullName.Length == oldNamespace.Length)
            return fullName.Equals(oldNamespace, StringComparison.Ordinal);

        // Prefix match with dot separator
        return fullName.Length > oldNamespace.Length
            && fullName[oldNamespace.Length] == '.'
            && fullName.StartsWith(oldNamespace, StringComparison.Ordinal);
    }

    /// <summary>
    /// Checks if the specified namespace name matches any of the old namespaces.
    /// </summary>
    /// <param name="namespaceName">The namespace name to check.</param>
    /// <returns>True if a matching namespace is found; otherwise, false.</returns>
    private static bool HasMatchingNamespace(string namespaceName)
    {
        var nameSpan = namespaceName.AsSpan();
        foreach (var ns in OldNamespaces)
        {
            if (IsNamespaceMatch(nameSpan, ns))
                return true;
        }
        return false;
    }
}