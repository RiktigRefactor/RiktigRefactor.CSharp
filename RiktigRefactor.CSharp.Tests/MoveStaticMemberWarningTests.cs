using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class MoveStaticMemberWarningTests
{
    const string Source = """
        class Order
        {
            public static int /*|*/Tax() => 2;
        }

        class Pricing
        {
        }

        class Program
        {
            static void Main()
            {
                System.Console.WriteLine(typeof(Order).GetMethod("Tax"));
            }
        }
        """;

    // Reflection looks for the member by its name in the type it was in.
    [Fact]
    public async Task WarnsWhenAStringEqualsTheMembersName()
    {
        var (files, selection) = SelectionMarkers.Strip(new Dictionary<string, string> { ["Program.cs"] = Source });
        var solution = TestWorkspace.CreateSolution(files);
        var documentId = TestWorkspace.FindDocument(solution, selection.File);

        var result = await MoveStaticMemberRefactoring.MoveAsync(solution, documentId, selection.Start, "Pricing", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Success, result.Status);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal(WarningCodes.StringMatchesOldName, warning.Code);
        Assert.Equal(new Position(14, 58), warning.Location!.Start);
    }
}
