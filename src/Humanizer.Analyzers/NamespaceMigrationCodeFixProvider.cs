using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Humanizer.Analyzers
{
    /// <summary>
    /// Provides a code fix for migrating namespaces to the Humanizer namespace.
    /// </summary>
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(NamespaceMigrationCodeFixProvider)), Shared]
    public class NamespaceMigrationCodeFixProvider : CodeFixProvider
    {
        private const string Title = "Update to Humanizer namespace";

        // Ordered by length (longest first) for optimal matching
        private static readonly FrozenSet<string> OldNamespaces = FrozenSet.ToFrozenSet(
            [
                "Humanizer.Localisation.CollectionFormatters",
                "Humanizer.Localisation.TimeToClockNotation",
                "Humanizer.Localisation.DateToOrdinalWords",
                "Humanizer.Localisation.NumberToWords",
                "Humanizer.Localisation.Formatters",
                "Humanizer.Localisation.Ordinalizers",
                "Humanizer.DateTimeHumanizeStrategy",
                "Humanizer.Configuration",
                "Humanizer.Localisation",
                "Humanizer.Inflections",
                "Humanizer.Bytes"
            ],
            StringComparer.Ordinal);

        /// <summary>
        /// Gets the diagnostic IDs that this code fix provider can fix.
        /// </summary>
        public sealed override ImmutableArray<string> FixableDiagnosticIds => [NamespaceMigrationAnalyzer.DiagnosticId];

        /// <summary>
        /// Gets the fix all provider for this code fix provider.
        /// </summary>
        /// <returns>A <see cref="FixAllProvider"/> that can be used to fix all occurrences of the diagnostic.</returns>
        public sealed override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

        /// <summary>
        /// Registers code fixes for the provided <see cref="CodeFixContext"/>.
        /// </summary>
        /// <param name="context">The context for the code fix.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
            if (root is null)
                return;

            var diagnostic = context.Diagnostics.First();
            var diagnosticSpan = diagnostic.Location.SourceSpan;
            var node = root.FindNode(diagnosticSpan);

            // The diagnostic is reported on the namespace name, so navigate up to the using directive
            var usingDirective = node.FirstAncestorOrSelf<UsingDirectiveSyntax>();
            if (usingDirective is not null)
            {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        title: Title,
                        createChangedDocument: c => ReplaceUsingDirectiveAsync(context.Document, usingDirective, c),
                        equivalenceKey: Title),
                    diagnostic);
                return;
            }

            // Handle qualified names (e.g., Humanizer.Bytes.ByteSize)
            if (node is QualifiedNameSyntax qualifiedName)
            {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        title: Title,
                        createChangedDocument: c => ReplaceQualifiedNameAsync(context.Document, qualifiedName, c),
                        equivalenceKey: Title),
                    diagnostic);
            }
        }

        /// <summary>
        /// Replaces the using directive with the new Humanizer namespace.
        /// </summary>
        /// <param name="document">The document containing the using directive.</param>
        /// <param name="usingDirective">The using directive to replace.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A task that represents the asynchronous operation, with a <see cref="Document"/> as the result.</returns>
        private static async Task<Document> ReplaceUsingDirectiveAsync(
            Document document,
            UsingDirectiveSyntax usingDirective, 
            CancellationToken cancellationToken)
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            if (root is null)
                return document;

            // Replace the namespace with "Humanizer"
            var newName = SyntaxFactory.IdentifierName("Humanizer");
            var newUsingDirective = usingDirective.WithName(newName);

            var updatedRoot = root.ReplaceNode(usingDirective, newUsingDirective);
            return document.WithSyntaxRoot(updatedRoot);
        }

        /// <summary>
        /// Replaces the qualified name with the new Humanizer namespace.
        /// </summary>
        /// <param name="document">The document containing the qualified name.</param>
        /// <param name="qualifiedName">The qualified name to replace.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A task that represents the asynchronous operation, with a <see cref="Document"/> as the result.</returns>
        private static async Task<Document> ReplaceQualifiedNameAsync(Document document, QualifiedNameSyntax qualifiedName, CancellationToken cancellationToken)
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            if (root is null)
                return document;

            // Find which old namespace this qualified name starts with
            var fullName = qualifiedName.ToString().AsSpan();
            ReadOnlySpan<char> matchedNamespace = default;

            foreach (var ns in OldNamespaces)
            {
                if (IsNamespaceMatch(fullName, ns.AsSpan()))
                {
                    matchedNamespace = ns.AsSpan();
                    break;
                }
            }

            if (matchedNamespace.IsEmpty)
                return document;

            // Replace the old namespace prefix with "Humanizer"
            var newNameText = GetReplacementName(fullName, matchedNamespace);

            var newQualifiedName = SyntaxFactory.ParseName(newNameText)
                .WithLeadingTrivia(qualifiedName.GetLeadingTrivia())
                .WithTrailingTrivia(qualifiedName.GetTrailingTrivia());

            var updatedRoot = root.ReplaceNode(qualifiedName, newQualifiedName);
            return document.WithSyntaxRoot(updatedRoot);
        }

        /// <summary>
        /// Determines whether the full name matches the old namespace.
        /// </summary>
        /// <param name="fullName">The full name to check.</param>
        /// <param name="oldNamespace">The old namespace to match against.</param>
        /// <returns><c>true</c> if the full name matches the old namespace; otherwise, <c>false</c>.</returns>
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
        /// Gets the replacement name for the qualified name based on the matched namespace.
        /// </summary>
        /// <param name="fullName">The full name of the qualified name.</param>
        /// <param name="matchedNamespace">The matched old namespace.</param>
        /// <returns>The new name with the Humanizer namespace.</returns>
        private static string GetReplacementName(ReadOnlySpan<char> fullName, ReadOnlySpan<char> matchedNamespace)
        {
            if (fullName.Length == matchedNamespace.Length)
                return "Humanizer";

            // Skip the matched namespace and the dot
            var startIndex = matchedNamespace.Length + 1;

            if (startIndex >= fullName.Length)
                return "Humanizer";

            // Use modern string concatenation with spans
            var remainder = fullName[startIndex..];

#if NET10_0_OR_GREATER
            return string.Concat("Humanizer.", remainder);
#else
            return string.Concat("Humanizer.", remainder.ToString());
#endif
        }
    }
}