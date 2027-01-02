using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Extraction;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Which statements only have uses of the variable <c>p</c> that are known to copy its value.</summary>
public class CopiedValuesTests
{
    const string Declarations = """
        using System;
        using System.Collections;
        using System.Collections.Generic;
        using System.Runtime.CompilerServices;

        struct Inner { public int Y; public Inner(int y) => Y = y; public void Show() { } }
        struct Point
        {
            public int X; public Inner Inner; public int[] Numbers; public InlineArray2<int> Pair; public bool Flag; public DayOfWeek Day; public Action Act;
            public int Auto { get; set; }
        }
        struct Converted { public static implicit operator Converted(in Point point) => default; public static int operator +(Converted left, in Point right) => 0; public static int operator -(Converted left, Point right) => 0; }
        class Bag : IEnumerable { public void Add(in Point point) { } public void Add(int number) { } public IEnumerator GetEnumerator() => null!; }
        static class Extensions
        {
            public static IEnumerator<int> GetEnumerator(this in Point point) => null!;
            public static void ByReference(this in Point point) { }
            public static void ByValue(this Point point) { }
            extension(in Point point) { public int Extra => 0; }
            extension(Point) { public static Point operator --(Point point) => point; public static Point operator -(Point point, int number) => point; }
            extension(ref Point point) { public void operator +=(int number) { } public void operator ++() { } }
        }
        """;

    [Theory]
    [InlineData("var q = p;")]
    [InlineData("int x = p.X;")]
    [InlineData("int x = p!.X;")]
    [InlineData("int x = p.Auto;")]
    [InlineData("Point q; q = p;")]
    [InlineData("p = new Point();")]
    [InlineData("p.X = 1;")]
    [InlineData("p.X += 1;")]
    [InlineData("p.X++;")]
    [InlineData("int x = 1; x += p.X;")]
    [InlineData("p.ByValue();")]
    [InlineData("Console.WriteLine(p.X);")]
    [InlineData("object o = p;")]
    [InlineData("long l = p.X;")]
    [InlineData("var t = (p, 1);")]
    [InlineData("bool b = p.X == 1 && p.Flag;")]
    [InlineData("int n = -p.X;")]
    [InlineData("int n = new Converted() - p;")]
    [InlineData("var q = p with { X = 2 };")]
    [InlineData("Point[] all = { p };")]
    [InlineData("var text = $\"{p.X}\";")]
    [InlineData("var q = p.Flag ? p : default;")]
    [InlineData("var q = true ? p : default;")]
    [InlineData("int n = p.Numbers[0];")]
    [InlineData("ref int r = ref p.Numbers[0];")]
    [InlineData("ref int r = ref (new int[3])[p.X];")]
    [InlineData("foreach (var n in p.Numbers) { }")]
    [InlineData("while (p.Flag) { }")]
    [InlineData("for (; p.Flag;) { }")]
    [InlineData("bool b = p.X is > 1 and not 5;")]
    [InlineData("int n = p.Day switch { DayOfWeek.Monday => 1, _ => 2 };")]
    [InlineData("switch (p.X) { case 1: break; }")]
    [InlineData("var length = p.Numbers?.Length;")]
    [InlineData("var numbers = p.Numbers ?? new int[1];")]
    [InlineData("p.Act();")]
    [InlineData("var name = nameof(p);")]
    [InlineData("Func<Point> f = () => p;")]
    [InlineData("p--;")]
    [InlineData("p -= 1;")]
    [InlineData("List<Point> all = [p];")]
    public void AUseThatCopiesTheValueIsAccepted(string statement) => Assert.True(IsCopied(statement));

    [Theory]
    [InlineData("ref Point r = ref p;")]
    [InlineData("ref Point r = ref p!;")]
    [InlineData("ref int r = ref p!.X;")]
    [InlineData("ref int r = ref checked(p.X);")]
    [InlineData("ref readonly int r = ref (p).X;")]
    [InlineData("ref int r = ref p.Pair[0];")]
    [InlineData("Point q = default; ref Point r = ref q; r = ref p;")]
    [InlineData("Point q = default; ref Point r = ref true ? ref p : ref q;")]
    [InlineData("Point q = default; ref Point r = ref true ? ref q : ref p!;")]
    [InlineData("Point q = default; int x = (true ? ref p : ref q).X;")]
    [InlineData("ref Point Get(ref Point p) { return ref p; }")]
    [InlineData("ref int Get(ref Point p) => ref p!.X;")]
    [InlineData("static void Take(in Point point) { } Take(p);")]
    [InlineData("static void Take(ref int number) { } Take(ref p.X);")]
    [InlineData("static void Take(out int number) { number = 1; } Take(out p.X);")]
    [InlineData("dynamic d = 1; d.Take(ref p);")]
    [InlineData("unsafe { int* a = &p.X; }")]
    [InlineData("var r = __makeref(p);")]
    [InlineData("Span<int> s = p.Pair;")]
    [InlineData("Converted c = p;")]
    [InlineData("int n = new Converted() + p;")]
    [InlineData("p += 1;")]
    [InlineData("p++;")]
    [InlineData("p.ByReference();")]
    [InlineData("int n = p.Extra;")]
    [InlineData("bool b = p is { Extra: 0 };")]
    [InlineData("int n = p switch { { X: 1 } => 1, _ => 2 };")]
    [InlineData("switch (p) { case { X: 1 }: break; }")]
    [InlineData("foreach (var n in p) { }")]
    [InlineData("foreach (var n in p.Pair) { }")]
    [InlineData("foreach (ref var n in p.Pair) { }")]
    [InlineData("int[] all = [.. p];")]
    [InlineData("var bag = new Bag { p };")]
    [InlineData("Bag bag = [p];")]
    [InlineData("ReadOnlySpan<Point> all = [p];")]
    [InlineData("int n = (p, 1) switch { ({ X: 1 }, 1) => 1, _ => 2 };")]
    [InlineData("p.Inner.Show();")]
    public void AUseThatPassesAReferenceIsNotAccepted(string statement) => Assert.False(IsCopied(statement));

    static bool IsCopied(string statement)
    {
        var code = Declarations + "class Program { static void Run(Point p) { " + statement + " } static void Main() { } }";
        var tree = CSharpSyntaxTree.ParseText(code, ProgramRunner.ParseOptions, cancellationToken: TestContext.Current.CancellationToken);
        var compilation = CSharpCompilation.Create("Program", [tree], ProgramRunner.References, new CSharpCompilationOptions(OutputKind.ConsoleApplication, allowUnsafe: true));
        Assert.DoesNotContain(compilation.GetDiagnostics(TestContext.Current.CancellationToken), diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
        var model = compilation.GetSemanticModel(tree);
        var copied = new CopiedValues(method => method.Name == "Show");
        var uses = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<IdentifierNameSyntax>().Where(name => name.Identifier.ValueText == "p").ToList();
        Assert.NotEmpty(uses);
        return uses.TrueForAll(name => copied.IsCopied(model.GetOperation(name, TestContext.Current.CancellationToken)!));
    }
}
