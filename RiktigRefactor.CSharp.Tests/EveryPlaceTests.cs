using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Tries the proven refactorings and Extract Method at every place of larger programs, where features meet that no test case combines,
/// and checks that every program they accept to change still compiles and prints the same.
/// By default it tries a sample of the places; with <c>RIKTIG_EVERY_PLACE=1</c> it tries all.
/// </summary>
public class EveryPlaceTests
{
    const int SampleSize = 60;
    const int LongestSelection = 3;

    static readonly bool TriesAllPlaces = Environment.GetEnvironmentVariable("RIKTIG_EVERY_PLACE") == "1";

    public static TheoryData<string> Programs { get; } = [.. Directory.EnumerateFiles(ProgramsDirectory(), "*.cs").Select(path => Path.GetFileName(path)).Order(StringComparer.Ordinal)];

    [Theory]
    [MemberData(nameof(Programs))]
    public Task ExtractIife(string program)
        => CheckAsync(program, Selections, (solution, document, span) => ExtractIifeRefactoring.ExtractAsync(solution, document, span, cancellationToken: TestContext.Current.CancellationToken));

    [Theory]
    [MemberData(nameof(Programs))]
    public Task ExtractMethod(string program)
        => CheckAsync(program, Selections, (solution, document, span) => ExtractMethodRefactoring.ExtractAsync(solution, document, span, "Extracted", cancellationToken: TestContext.Current.CancellationToken));

    [Theory]
    [MemberData(nameof(Programs))]
    public Task Rename(string program)
        => CheckAsync(program, Declarations, (solution, document, span) => RenameRefactoring.RenameAsync(solution, document, span.Start, "renamed", TestContext.Current.CancellationToken));

    [Theory]
    [MemberData(nameof(Programs))]
    public Task MoveStaticMember(string program)
        => CheckAsync(program, Members, (solution, document, span) => MoveStaticMemberRefactoring.MoveAsync(solution, document, span.Start, "Target", widenAccessibility: true, cancellationToken: TestContext.Current.CancellationToken));

    static async Task CheckAsync(string program, Func<SyntaxNode, IEnumerable<TextSpan>> findPlaces, Func<Solution, DocumentId, TextSpan, Task<RefactoringResult>> refactor)
    {
        var code = await File.ReadAllTextAsync(Path.Combine(ProgramsDirectory(), program), TestContext.Current.CancellationToken) + "\nclass Target\n{\n}\n";
        var files = new Dictionary<string, string>(StringComparer.Ordinal) { [program] = code };
        var runBefore = ProgramRunner.Run(files);
        Assert.Null(runBefore.Failure);

        var solution = TestWorkspace.CreateSolution(files);
        var document = TestWorkspace.FindDocument(solution, program);
        var root = await solution.GetDocument(document)!.GetSyntaxRootAsync(TestContext.Current.CancellationToken);
        var places = findPlaces(root!).Distinct().ToArray();
        if (!TriesAllPlaces)
        {
            new Random(program.Length).Shuffle(places);
            places = places[..Math.Min(SampleSize, places.Length)];
        }

        var accepted = 0;
        var changed = new List<string>();
        foreach (var place in places)
        {
            var result = await refactor(solution, document, place);
            if (result.Status != RefactoringStatus.Success)
            {
                continue;
            }

            accepted++;
            var runAfter = ProgramRunner.Run(await TestWorkspace.ReadFilesAsync(result.NewSolution!));
            if (runAfter != runBefore)
            {
                changed.Add($"{root!.SyntaxTree.GetLineSpan(place).StartLinePosition.Line + 1}: {code.Substring(place.Start, place.Length)}\n{runAfter}");
            }
        }

        TestContext.Current.TestOutputHelper!.WriteLine($"{accepted} of {places.Length} places accepted.");
        Assert.Empty(changed);
    }

    internal static IEnumerable<TextSpan> Selections(SyntaxNode root)
    {
        var expressions = root.DescendantNodes().OfType<ExpressionSyntax>().Select(expression => expression.Span);
        var statementLists = root.DescendantNodes().Select(node => node switch
        {
            BlockSyntax block => block.Statements,
            SwitchSectionSyntax section => section.Statements,
            _ => default,
        });
        var runs = from statements in statementLists
                   from first in Enumerable.Range(0, statements.Count)
                   from length in Enumerable.Range(1, Math.Min(LongestSelection, statements.Count - first))
                   select TextSpan.FromBounds(statements[first].SpanStart, statements[first + length - 1].Span.End);
        return expressions.Concat(runs);
    }

    static IEnumerable<TextSpan> Declarations(SyntaxNode root) => root.DescendantNodes().Select(DeclaredName).Where(name => name != default).Select(name => name.Span);

    static IEnumerable<TextSpan> Members(SyntaxNode root)
        => root.DescendantNodes().Where(node => node is MemberDeclarationSyntax or VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax })
            .Select(DeclaredName).Where(name => name != default).Select(name => name.Span);

    static SyntaxToken DeclaredName(SyntaxNode node) => node switch
    {
        BaseTypeDeclarationSyntax type => type.Identifier,
        MethodDeclarationSyntax method => method.Identifier,
        PropertyDeclarationSyntax property => property.Identifier,
        LocalFunctionStatementSyntax function => function.Identifier,
        VariableDeclaratorSyntax variable => variable.Identifier,
        SingleVariableDesignationSyntax variable => variable.Identifier,
        ParameterSyntax parameter => parameter.Identifier,
        ForEachStatementSyntax loop => loop.Identifier,
        FromClauseSyntax clause => clause.Identifier,
        LetClauseSyntax clause => clause.Identifier,
        LabeledStatementSyntax label => label.Identifier,
        _ => default,
    };

    static string ProgramsDirectory([CallerFilePath] string thisFile = "") => Path.Combine(Path.GetDirectoryName(thisFile)!, "Cases", "EveryPlace");
}
