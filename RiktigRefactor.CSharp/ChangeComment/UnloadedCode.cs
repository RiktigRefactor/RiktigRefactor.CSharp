using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ChangeComment;

/// <summary>
/// What the edit of a comment could change where a project compiles files that are not loaded (<see cref="ConditionalSourceFiles"/>).
/// The code of the edited file stays the same in every configuration (<see cref="ConditionalRegions"/>), so it can matter only to what reads the text of the file or names a place in it.
/// </summary>
public static class UnloadedCode
{
    static readonly string[] NamesOfInterceptorProperties = ["InterceptorsNamespaces", "InterceptorsPreviewNamespaces"];

    /// <summary>The SDK allows interceptors in these for its own source generators, which write them again for the changed file.</summary>
    static readonly string[] NamespacesOfGeneratedInterceptors = ["Microsoft.AspNetCore.Http.Generated", "Microsoft.Extensions.Configuration.Binder.SourceGeneration", "Microsoft.Extensions.Validation.Generated"];

    /// <summary>The source generators in these write the same whatever the comments say.</summary>
    static readonly string[] PacksWithKnownGenerators = ["Microsoft.NETCore.App.Ref", "Microsoft.AspNetCore.App.Ref"];

    /// <param name="copies">The syntax tree of the file in each project that compiles it, before the edit.</param>
    /// <returns>A reason to refuse, and, apart from it, one that <c>allowCallerInfoChanges</c> makes a warning.</returns>
    public static (RefusalReason? Problem, RefusalReason? CallerInfo) FindProblems(Solution solution, CommentedFile file, IReadOnlyList<SyntaxNode> copies, CommentEdit edit, CancellationToken cancellationToken)
    {
        var unloaded = ConditionalSourceFiles.FindProblems(solution).ToList();
        if (unloaded.Count == 0)
        {
            return (null, null);
        }

        var problem = unloaded.Select(found => FindReader(found.Projects, found.Elements, found.Problem)).FirstOrDefault(problem => problem is not null);
        var found = unloaded[0].Problem with { Location = Ranges.FromSpan(file.Path, file.Text, edit.Span) };
        return (problem ?? FindNewLineInInterpolation(copies, edit, found), FindCall(copies, edit, found, cancellationToken));
    }

    /// <summary>Finds what may read the comments of the project, or name places in its files, in a configuration that is not loaded.</summary>
    static RefusalReason? FindReader(IReadOnlyList<Project> projects, List<XElement> elements, RefusalReason problem)
    {
        if (elements.Find(MayAddReader) is { } hidden)
        {
            return ConditionalSourceFiles.Refuse(projects[0].FilePath, hidden);
        }

        if (projects.SelectMany(project => project.AnalyzerReferences).FirstOrDefault(MayReadComments) is { } generator)
        {
            return problem with { Message = $"{problem.Message} With other files, the source generator `{generator.Display}` could write other code because of the comment." };
        }

        return elements.Exists(AllowsInterceptors) || projects.Any(AllowsInterceptors)
            ? problem with { Message = $"{problem.Message} The project allows interceptors, and one in a file that is not loaded could name a place in this file, which the change could move." }
            : null;
    }

    static RefusalReason? FindNewLineInInterpolation(IReadOnlyList<SyntaxNode> copies, CommentEdit edit, RefusalReason problem)
        => SourceText.From(edit.NewText).Lines.Count > 1 && copies.Any(root => root.DescendantNodes().OfType<InterpolatedStringExpressionSyntax>().Any(text => text.Span.Contains(edit.Span)))
            ? problem with { Message = $"{problem.Message} The new comment has a line break in a string interpolation, which is an error before C# 11." }
            : null;

    static RefusalReason? FindCall(IReadOnlyList<SyntaxNode> copies, CommentEdit edit, RefusalReason problem, CancellationToken cancellationToken)
    {
        // In another configuration, an `#if` can put a call around the comment.
        return copies.Any(root => root.DescendantNodes().Any(IsPassedWithComment) || OtherConfigurations.MayHave(root, IsPassedWithComment, cancellationToken))
            ? problem with { Message = $"{problem.Message} The comment is inside an expression, or may be in another configuration, whose text a call can receive there by `[CallerArgumentExpression]`.", Suggestion = CallerInfoChanges.Suggestion }
            : null;

        bool IsPassedWithComment(SyntaxNode node) => node is ExpressionSyntax expression && expression.Span.Contains(edit.Span) && MayBePassedToACall(expression);
    }

    /// <summary>
    /// Whether a call, also one that the compiler makes for a query, an interpolated string or a collection, could receive the text of the expression.
    /// That can be so for each part of a larger expression, and not for what is only run, returned or assigned.
    /// </summary>
    static bool MayBePassedToACall(ExpressionSyntax expression)
        => expression is QueryExpressionSyntax
            || expression.Parent is not (ExpressionStatementSyntax or ReturnStatementSyntax or ArrowExpressionClauseSyntax or EqualsValueClauseSyntax { Parent.Parent.Parent: LocalDeclarationStatementSyntax or FieldDeclarationSyntax });

    /// <summary>Whether the build may give the compiler a source generator, an encoding of the files or interceptors that are not loaded. The other options change only what the same code means.</summary>
    static bool MayAddReader(XElement element)
        => BuildFiles.IsUnknownImport(element)
            || element.Name.LocalName is "CompilerResponseFile" or "Csc"
            || (ConditionalSourceFiles.IsInTarget(element) && ConditionalSourceFiles.DefinedName(element)?.ToUpperInvariant() switch
            {
                "CODEPAGE" or "FEATURES" => true,
                "@ANALYZER" or "@PROJECTREFERENCE" => !SetsOnly(element, "Remove"),
                "@PACKAGEREFERENCE" => !(SetsOnly(element, "Remove", "Update", "PrivateAssets") && KeepsAnalyzersPrivate(element)),
                _ => false,
            });

    static bool SetsOnly(XElement element, params string[] names)
        => element.Attributes().Select(attribute => attribute.Name.LocalName).Concat(element.Elements().Select(child => child.Name.LocalName)).Except(names.Append("Condition"), StringComparer.OrdinalIgnoreCase).FirstOrDefault() is null;

    /// <summary>Without this, the projects that use the project get the source generators of its package.</summary>
    static bool KeepsAnalyzersPrivate(XElement element)
        => element.Attributes().Where(attribute => attribute.Name.LocalName == "PrivateAssets").Select(attribute => attribute.Value)
            .Concat(element.Elements().Where(child => child.Name.LocalName == "PrivateAssets").Select(child => child.Value))
            .All(assets => assets.Contains("analyzers", StringComparison.OrdinalIgnoreCase) || assets.Trim().Equals("all", StringComparison.OrdinalIgnoreCase));

    static bool MayReadComments(AnalyzerReference reference)
        => reference.GetGenerators(LanguageNames.CSharp).Any()
            && reference.FullPath?.Split('/', '\\').Intersect(PacksWithKnownGenerators, StringComparer.OrdinalIgnoreCase).Any() != true;

    static bool AllowsInterceptors(XElement element)
        => ConditionalSourceFiles.DefinedName(element) is { } name
            && (NamesOfInterceptorProperties.Contains(name, StringComparer.OrdinalIgnoreCase)
                || (name.Equals("Features", StringComparison.OrdinalIgnoreCase) && element.Value.Contains("Interceptors", StringComparison.OrdinalIgnoreCase)));

    static bool AllowsInterceptors(Project project)
        => project.ParseOptions?.Features
            .Where(feature => feature.Key.StartsWith("Interceptors", StringComparison.OrdinalIgnoreCase))
            .SelectMany(feature => feature.Value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Except(NamespacesOfGeneratedInterceptors, StringComparer.Ordinal)
            .Any() == true;
}
