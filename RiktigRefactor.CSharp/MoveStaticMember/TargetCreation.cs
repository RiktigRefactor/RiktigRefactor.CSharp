using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>
/// Creates a target that doesn't exist: a top-level static class in a file of its own next to the member's file, in the namespace the target's name gives.
/// The move is planned in <see cref="Solution"/>, which already has the empty class, and verified against the original solution, to which the file is added.
/// </summary>
public class TargetCreation
{
    const string Anchor = "created-target";

    readonly string[] _namespaceParts;
    readonly string _typeName;
    readonly string _accessibility;
    readonly bool _isFileScoped;
    readonly string _indentUnit;
    readonly string _name;
    readonly IReadOnlyList<string> _folders;
    readonly string? _filePath;
    readonly Encoding? _encoding;

    TargetCreation(string[] parts, string accessibility, bool isFileScoped, string indentUnit, string newline, Document sourceDocument, Encoding? encoding)
    {
        this._namespaceParts = parts[..^1];
        this._typeName = parts[^1];
        this._accessibility = accessibility;
        this._isFileScoped = isFileScoped;
        this._indentUnit = indentUnit;
        Newline = newline;
        this._name = WithFileName(sourceDocument.Name, FileName);
        this._folders = sourceDocument.Folders;
        this._filePath = sourceDocument.FilePath is { } path ? WithFileName(path, FileName) : null;
        this._encoding = encoding;
        Solution = sourceDocument.Project.Solution;
        DocumentId = DocumentId.CreateNewId(sourceDocument.Project.Id, this._name);
    }

    /// <summary>Gets the original solution with the empty class added.</summary>
    public Solution Solution { get; private set; }

    public DocumentId DocumentId { get; }

    public string Newline { get; }

    /// <summary>Gets the indentation of a member of the new class.</summary>
    public string MemberIndent => this._namespaceParts.Length > 0 && !this._isFileScoped ? this._indentUnit + this._indentUnit : this._indentUnit;

    /// <summary>Gets the new file's path, or its name when the source document has no path.</summary>
    public string NewFilePath => this._filePath ?? this._name;

    string FileName => this._typeName + ".cs";

    /// <summary>True when <paramref name="target"/> is a name the option could create, because nothing has it yet.</summary>
    public static bool CouldCreate(Compilation compilation, string target)
        => ParseName(target) is { } parts && FindExisting(compilation, parts) is null;

    public static async Task<(TargetCreation? Creation, RefusalReason? Refusal)> PlanAsync(
        Solution solution,
        ISymbol member,
        MemberDeclarationSyntax declaration,
        string target,
        bool checkPreconditions,
        CancellationToken cancellationToken)
    {
        var location = Ranges.FromLocation(member.Locations[0]);
        if (ParseName(target) is not { } parts)
        {
            return (null, new RefusalReason(RefusalCodes.InvalidIdentifier, $"`{target}` is not a namespace-qualified name of identifiers that aren't keywords, so no type can be created for it.", location, "Write the target's namespace-qualified name, such as `Shop.Pricing`."));
        }

        var sourceDocument = solution.GetDocument(declaration.SyntaxTree)!;
        if (sourceDocument is SourceGeneratedDocument)
        {
            return (null, new RefusalReason(RefusalCodes.InvalidTarget, "The member is in a generated file, so there is no directory to create the target's file in.", location, null));
        }

        var compilation = (await sourceDocument.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
        var sourceText = await sourceDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var root = await sourceDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var accessibility = await NeedsPublicAsync(solution, member, sourceDocument.Project.Id, compilation, cancellationToken).ConfigureAwait(false) ? "public" : "internal";
        var creation = new TargetCreation(
            parts,
            accessibility,
            root is CompilationUnitSyntax { Members: [FileScopedNamespaceDeclarationSyntax, ..] },
            DeclarationMove.IndentationOf(sourceText, declaration).Contains('\t', StringComparison.Ordinal) ? "\t" : "    ",
            sourceText.ToString().Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n",
            sourceDocument,
            sourceText.Encoding);
        if (checkPreconditions)
        {
            var problem = FindExisting(compilation, parts)
                ?? creation.FindExistingFile(solution)
                ?? NewFileBuildInclusion.FindProblem(sourceDocument.Project, creation.NewFilePath)
                ?? await FindNewNameInDisabledTextAsync(solution, compilation, parts, cancellationToken).ConfigureAwait(false);
            if (problem is not null)
            {
                return (null, problem with { Location = problem.Location ?? location });
            }
        }

        creation.Solution = solution.AddDocument(creation.DocumentId, creation._name, SourceText.From(Render(creation.Skeleton()), sourceText.Encoding), creation._folders, creation._filePath);
        return (creation, null);
    }

    /// <summary>The new file: the `using`s the member needs, then the class holding it, with every name checked.</summary>
    public CreatedDocument Document(INamedTypeSymbol createdType, IReadOnlyList<SourcePiece> usings, IReadOnlyList<SourcePiece> moved)
    {
        List<SourcePiece> pieces = [.. usings];
        if (usings.Count > 0)
        {
            pieces.Add(new LiteralPiece(Newline));
        }

        var (header, footer) = Layout(NamespaceName(createdType.ContainingNamespace), new DeclarationPiece(this._typeName, Anchor));
        pieces.AddRange([.. header, .. moved, .. footer]);
        return new CreatedDocument(DocumentId, this._name, this._folders, this._filePath, this._encoding, pieces);
    }

    public Warning Warning(Location memberLocation)
        => new(WarningCodes.TargetCreated, $"`{string.Join(".", [.. this._namespaceParts, this._typeName])}` is created as {this._accessibility} static class in `{NewFilePath.Replace('\\', '/')}`.", Ranges.FromLocation(memberLocation));

    /// <summary>The parts of the qualified name, or null unless each is an identifier that is not a keyword, contextual ones included.</summary>
    static string[]? ParseName(string target)
    {
        var unqualified = target.StartsWith("global::", StringComparison.Ordinal) ? target["global::".Length..] : target;
        var parts = unqualified.Split('.');
        var isValid = parts.All(part => SyntaxFacts.IsValidIdentifier(part)
            && SyntaxFacts.GetKeywordKind(part) == SyntaxKind.None
            && SyntaxFacts.GetContextualKeywordKind(part) == SyntaxKind.None);
        return isValid ? parts : null;
    }

    /// <summary>A refusal if a type or namespace, in the project or what it references, has the name or a containing type's name.</summary>
    static RefusalReason? FindExisting(Compilation compilation, string[] parts)
    {
        INamespaceSymbol? current = compilation.GlobalNamespace;
        for (var index = 0; index < parts.Length && current is not null; index++)
        {
            var name = string.Join(".", parts[..(index + 1)]);
            if (!current.GetTypeMembers(parts[index]).IsEmpty)
            {
                var message = index == parts.Length - 1
                    ? $"`{name}` exists, but is not a class, struct or record with a body declared in the same project as the member."
                    : $"`{name}` is a type, and only a top-level type can be created, in a file of its own.";
                return new RefusalReason(RefusalCodes.InvalidTarget, message, null, null);
            }

            current = current.GetNamespaceMembers().FirstOrDefault(child => child.Name == parts[index]);
            if (current is not null && index == parts.Length - 1)
            {
                return new RefusalReason(RefusalCodes.InvalidTarget, $"`{name}` is a namespace.", null, null);
            }
        }

        return null;
    }

    /// <summary>In a configuration that compiles a disabled region, a name there could bind to the new type or namespace, which can't be checked.</summary>
    static async Task<RefusalReason?> FindNewNameInDisabledTextAsync(Solution solution, Compilation compilation, string[] parts, CancellationToken cancellationToken)
    {
        foreach (var name in NewNames(compilation, parts))
        {
            if (await MethodTargets.FindDisabledTextMentioningAsync(solution, name, cancellationToken).ConfigureAwait(false) is { } disabled)
            {
                return new RefusalReason(RefusalCodes.PreprocessorRegion, $"A conditionally compiled region mentions `{name}`, which the new type would declare, so what it refers to there can't be checked.", Ranges.FromLocation(disabled), null);
            }
        }

        return null;
    }

    /// <summary>The names the new type declares: its own, and those of the namespaces in its qualifier that don't exist yet.</summary>
    static IEnumerable<string> NewNames(Compilation compilation, string[] parts)
    {
        INamespaceSymbol? current = compilation.GlobalNamespace;
        for (var index = 0; index < parts.Length - 1; index++)
        {
            current = current?.GetNamespaceMembers().FirstOrDefault(child => child.Name == parts[index]);
            if (current is null)
            {
                yield return parts[index];
            }
        }

        yield return parts[^1];
    }

    /// <summary>
    /// The class must be public if a reference to the member is in a project that can't see the source project's internals.
    /// The member keeps its own accessibility, so it stays as accessible as before.
    /// </summary>
    static async Task<bool> NeedsPublicAsync(Solution solution, ISymbol member, ProjectId sourceProject, Compilation sourceCompilation, CancellationToken cancellationToken)
    {
        foreach (var location in await MethodTargets.FindReferenceLocationsAsync(solution, member, cancellationToken).ConfigureAwait(false))
        {
            var project = solution.GetDocument(location.SourceTree)?.Project;
            if (project is null || project.Id == sourceProject)
            {
                continue;
            }

            var compilation = (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            if (!sourceCompilation.Assembly.GivesAccessTo(compilation.Assembly))
            {
                return true;
            }
        }

        return false;
    }

    RefusalReason? FindExistingFile(Solution solution)
    {
        var documents = solution.Projects.SelectMany(project => project.Documents.Concat(project.AdditionalDocuments).Concat(project.AnalyzerConfigDocuments));
        var isInSolution = documents.Any(document => SamePath(document.FilePath ?? document.Name, NewFilePath));
        var isOnDisk = this._filePath is not null && Path.IsPathRooted(this._filePath) && (File.Exists(this._filePath) || Directory.Exists(this._filePath));
        return isInSolution || isOnDisk
            ? new RefusalReason(RefusalCodes.TargetFileExists, $"The new type's file `{FileName}` already exists.", null, "Pick another name for the target, or move the member to the type in that file.")
            : null;
    }

    static bool SamePath(string first, string second)
        => string.Equals(first.Replace('\\', '/'), second.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase);

    static string WithFileName(string path, string fileName) => path[..(path.LastIndexOfAny(['/', '\\']) + 1)] + fileName;

    static string Render(IEnumerable<SourcePiece> pieces) => string.Concat(pieces.Select(piece => piece switch
    {
        LiteralPiece literal => literal.Text,
        NamePiece name => name.Text,
        DeclarationPiece declaration => declaration.Text,
        _ => throw new InvalidOperationException($"Unexpected piece {piece}."),
    }));

    List<SourcePiece> Skeleton()
    {
        var (header, footer) = Layout([new LiteralPiece(string.Join(".", this._namespaceParts))], new LiteralPiece(this._typeName));
        return [.. header, .. footer];
    }

    /// <summary>The text before and after the class's members: a block-scoped namespace like the source file's, or a file-scoped one if it has one.</summary>
    (List<SourcePiece> Header, List<SourcePiece> Footer) Layout(IReadOnlyList<SourcePiece> namespaceName, SourcePiece typeName)
    {
        var newline = Newline;
        List<SourcePiece> ClassHeader(string indent) => [new LiteralPiece($"{indent}{this._accessibility} static class "), typeName, new LiteralPiece($"{newline}{indent}{{{newline}")];
        if (this._namespaceParts.Length == 0)
        {
            return (ClassHeader(string.Empty), [new LiteralPiece($"}}{newline}")]);
        }

        if (this._isFileScoped)
        {
            return ([new LiteralPiece("namespace "), .. namespaceName, new LiteralPiece($";{newline}{newline}"), .. ClassHeader(string.Empty)], [new LiteralPiece($"}}{newline}")]);
        }

        return (
            [new LiteralPiece("namespace "), .. namespaceName, new LiteralPiece($"{newline}{{{newline}"), .. ClassHeader(this._indentUnit)],
            [new LiteralPiece($"{this._indentUnit}}}{newline}}}{newline}")]);
    }

    static List<SourcePiece> NamespaceName(INamespaceSymbol createdNamespace)
        => ImportsForMovedDeclaration.NamespaceName(createdNamespace);
}
