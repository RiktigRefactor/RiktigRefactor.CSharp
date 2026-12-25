using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.IfStatements;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Tells whether a file declares the same in every build configuration.
/// What code binds to, and how it converts, depends on declarations, and never on what is in the body of another member,
/// so an <c>#if</c> that only changes statements makes no difference outside the member it is in.
/// </summary>
public static class DeclarationsByConfiguration
{
    /// <summary>With more symbols, there are too many combinations to parse.</summary>
    const int MostSymbols = 6;

    const string InitMarkerNamespace = "System.Runtime.CompilerServices";
    const string InitMarkerType = "IsExternalInit";

    /// <summary>Which symbols may differ is part of the question, because projects can share a tree.</summary>
    static readonly ConditionalWeakTable<SyntaxTree, ConcurrentDictionary<string, bool>> Answers = [];

    /// <param name="mayDiffer">Whether another configuration can define a symbol that this one does not, or the reverse.</param>
    public static bool AreTheSame(SyntaxTree tree, Func<string, bool> mayDiffer, CancellationToken cancellationToken)
    {
        var root = tree.GetRoot(cancellationToken);
        var symbols = ConditionalSymbols.Read(root).All.Where(mayDiffer).ToList();
        return Answers.GetOrCreateValue(tree).GetOrAdd(string.Join(' ', symbols), _ => Compare(root, symbols, cancellationToken));
    }

    static bool Compare(SyntaxNode root, List<string> symbols, CancellationToken cancellationToken)
    {
        if (symbols.Count > MostSymbols)
        {
            return false;
        }

        var here = Declarations(root);
        return OtherConfigurations.OtherRoots(root, symbols, cancellationToken)
            .Where(OtherConfigurations.Compiles)
            .All(other => Declarations(other).SequenceEqual(here, StringComparer.Ordinal));
    }

    /// <summary>All tokens but those in the bodies of members, and a word that tells whether the file has code that can make a pointer from a reference, which matters wherever it is.</summary>
    static List<string> Declarations(SyntaxNode root)
        => [.. root.DescendantTokens(node => !IsBody(node) && !IsInitMarker(node)).Select(token => token.Text), UnsafeCode.IsIn(root) ? "unsafe code" : "no unsafe code"];

    /// <summary>The body of a static constructor is not left out, because it decides when the type is initialized.</summary>
    static bool IsBody(SyntaxNode node) => node.Parent switch
    {
        ConstructorDeclarationSyntax constructor when constructor.Modifiers.Any(SyntaxKind.StaticKeyword) => false,
        BaseMethodDeclarationSyntax or AccessorDeclarationSyntax => node is BlockSyntax or ArrowExpressionClauseSyntax,
        PropertyDeclarationSyntax or IndexerDeclarationSyntax => node is ArrowExpressionClauseSyntax,
        _ => false,
    };

    /// <summary>
    /// The type that marks `init` accessors, which packages declare for frameworks without it, and leave out when a symbol says so.
    /// Where an `init` accessor needs it, code does not compile without it, and nothing else uses it.
    /// </summary>
    static bool IsInitMarker(SyntaxNode node)
        => node is BaseNamespaceDeclarationSyntax { Externs.Count: 0 } space
            && space.Name.ToString() == InitMarkerNamespace
            && space.Members is [ClassDeclarationSyntax { Identifier.ValueText: InitMarkerType, Members.Count: 0 }];
}
