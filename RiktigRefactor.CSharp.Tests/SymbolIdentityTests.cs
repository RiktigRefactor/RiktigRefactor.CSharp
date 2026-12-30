using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tests;

public class SymbolIdentityTests
{
    [Fact]
    public async Task TheMethodsThatTheCompilerGivesARecordAreNotMistakenForEachOther()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = "record Shape; record Circle(int Radius) : Shape; class Program { static void Main() { } }" });
        var compilation = (await solution.Projects.Single().GetCompilationAsync(TestContext.Current.CancellationToken))!;
        var methods = compilation.GetTypeByMetadataName("Circle")!.GetMembers().OfType<IMethodSymbol>().Where(method => method.AssociatedSymbol is null).ToList();

        var sharedIdentities = methods.GroupBy(method => SymbolIdentity.Describe(solution, method)).Where(sameIdentity => sameIdentity.Count() > 1);

        Assert.Equal(["Circle", "Shape", "object"], methods.Where(method => method.Name == "Equals").Select(method => method.Parameters[0].Type.WithNullableAnnotation(NullableAnnotation.None).ToDisplayString()).Order(StringComparer.Ordinal));
        Assert.Empty(sharedIdentities.Select(methodsWithIdentity => string.Join(", ", methodsWithIdentity)));
    }
}
