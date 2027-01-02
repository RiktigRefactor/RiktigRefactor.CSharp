using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;
using static RiktigRefactor.CSharp.Tests.Infrastructure.GeneratorWorkspace;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Extract Method in workspaces the case format can't express: source generators, and files that several projects compile.</summary>
public class ExtractMethodWorkspaceTests
{
    // Only the selection and the end of its member are rewritten, so generated code that calls the method around it needs no edit.
    [Fact]
    public async Task ExtractsFromAMethodThatGeneratedCodeCalls()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Report { public static int Run() => Order.Tax(8); }");
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Report.Run() != 2) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // The generated part of the type is not in any file the user sees, and it uses the name.
    [Fact]
    public async Task RefusesANameThatAGeneratedPartOfTheTypeUses()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static partial class Order { static int Quarter(long amount) => 0; public static int Run() => Quarter(8); }");
        solution = AddDocument(solution, "Order.cs", "static partial class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Order.Run() != 0) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.NameCollision, Assert.Single(result.Reasons).Code);
    }

    // Generated code that looks a private method up by the name is not in any file the user sees.
    [Fact]
    public async Task RefusesANameThatAStringInGeneratedCodeEquals()
    {
        var solution = ProjectWithGenerator("Generated.txt", "static class Lookup { public static bool HasQuarter() => typeof(Order).GetMethod(\"Quarter\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static) is not null; }");
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Lookup.HasQuarter() || Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.StringNamesSymbol, Assert.Single(result.Reasons).Code);
    }

    // The generator lists every method, so a new one changes the generated `MemberNames.All`.
    [Fact]
    public async Task RefusesWhenTheNewMethodChangesGeneratedCode()
    {
        var solution = ProjectWithGenerator("MemberNames.marker", string.Empty);
        solution = AddDocument(solution, "Order.cs", "static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (MemberNames.All != \"Main,Tax\" || Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await ExtractAsync(solution, "Order.cs", "amount / 4", "Quarter");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    // The variable is an int in one project and a long in the other, so each would need another method.
    [Fact]
    public async Task RefusesWhenProjectsSharingTheFileNeedDifferentMethods()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = long;");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    // The name is free in the project the file was given in, but taken in the other one that compiles it.
    [Fact]
    public async Task RefusesANameThatIsTakenInAnotherProjectSharingTheFile()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = int; static class Quarter { }");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.NameCollision, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task ChangesEveryCopyOfASharedFile()
    {
        var result = await ExtractFromSharedFileAsync("global using Number = int;", "global using Number = int;");

        Assert.Equal(RefactoringStatus.Success, result.Status);
        var texts = await Task.WhenAll(result.NewSolution!.Projects.Select(async project => (await project.Documents.Single(document => document.Name == "Shared.cs").GetTextAsync(TestContext.Current.CancellationToken)).ToString()));
        Assert.Equal(2, texts.Length);
        Assert.Contains("private static int Quarter(int amount) => amount / 4;", texts[0]);
        Assert.Equal(texts[0], texts[1]);
    }

    // Errors elsewhere would hide those the change adds, since the check after extracting compares the errors before and after.
    [Theory]
    [InlineData("static void Other() { if (true { } }")]
    [InlineData("static void Other() { int b = ; }")]
    [InlineData("static void Other() { Undeclared(); }")]
    public async Task RefusesWhenTheProjectDoesNotCompile(string otherMethod)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Program.cs"] = "class Program { static void Main() { int a = 1; System.Console.WriteLine(a + 2); } " + otherMethod + " }",
        });

        var result = await ExtractAsync(solution, "Program.cs", "a + 2", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.InputHasErrors, Assert.Single(result.Reasons).Code);
    }

    // A warning changes nothing the program does, so one that the change adds is no reason to refuse, even where the project makes warnings errors.
    [Fact]
    public async Task ExtractsWhenTheChangeAddsAWarningThatTheProjectMakesAnError()
    {
        var solution = WarningsAsErrors("class Program { static void Main() { int? count = null; count = 5; System.Console.WriteLine(count.Value); } }");

        var result = await ExtractAsync(solution, "Program.cs", "count = 5;", "Five");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // A warning that the project makes an error before the change is not a compile error of the input.
    [Fact]
    public async Task ExtractsWhenTheProjectHasAWarningThatItMakesAnError()
    {
        var solution = WarningsAsErrors("class Program { static void Main() { string? text = null; System.Console.WriteLine(text.Length + 1); int a = 1; System.Console.WriteLine(a + 2); } }");

        var result = await ExtractAsync(solution, "Program.cs", "a + 2", "Sum");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // The `var` local is not null where it is returned, so the method returns the type that is not nullable, and the code after the call gets no warning.
    [Fact]
    public async Task ReturnsTheTypeThatIsNotNullableWhereTheProjectMakesWarningsErrors()
    {
        var solution = WarningsAsErrors("class Program { static void Main() { var builder = new System.Text.StringBuilder(); builder.Append(1); System.Console.WriteLine(builder.Length); } }");

        var result = await ExtractAsync(solution, "Program.cs", "var builder = new System.Text.StringBuilder();", "NewBuilder");

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        var text = (await result.NewSolution!.Projects.Single().Documents.Single().GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        Assert.Contains("private static System.Text.StringBuilder NewBuilder()", text);
    }

    // A project that the project uses compiles other code with DEBUG, which could change the selection's types there.
    [Fact]
    public async Task RefusesWhenAReferencedProjectHasCodeThatAnotherConfigurationCompiles()
    {
        var solution = TestWorkspace.CreateSolution(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Lib/Numbers.cs"] = "public static class Numbers {\n#if DEBUG\n public static long Big() => 4000000000;\n#else\n public static int Big() => 2000000000;\n#endif\n}",
                ["App/Program.cs"] = "class Program { static void Main() { var sum = Numbers.Big() + 1; System.Console.WriteLine(sum); } }",
            },
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["Lib"] = [], ["App"] = ["Lib"] });
        var document = solution.Projects.Single(project => project.Name == "App").Documents.Single();
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var selected = "Numbers.Big() + 1";

        var result = await ExtractMethodRefactoring.ExtractAsync(solution, document.Id, new TextSpan(text.IndexOf(selected, StringComparison.Ordinal), selected.Length), "Sum", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.PreprocessorRegion, Assert.Single(result.Reasons).Code);
    }

    // Roslyn is trusted not to keep a pointer to a struct that one of its members is called on.
    [Fact]
    public async Task ExtractsAReadOfAStructOfTheCompiler()
    {
        const string Program = "using Microsoft.CodeAnalysis.Text; class Program { static int End(TextSpan span) { return span.Start + span.Length; } static void Main() { if (End(new TextSpan(1, 2)) != 3) throw new System.Exception(); } }";
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = Program });
        solution = solution.AddMetadataReference(solution.ProjectIds.Single(), MetadataReference.CreateFromFile(typeof(TextSpan).Assembly.Location));

        var result = await ExtractAsync(solution, "Program.cs", "span.Start + span.Length", "Sum");

        Assert.Equal(RefactoringStatus.Success, result.Status);
    }

    // The code of a compiled library can't be read, so its members may keep a pointer to the struct that they are called on.
    [Fact]
    public async Task RefusesAReadOfAStructOfAnUnknownLibrary()
    {
        const string Program = "class Program { static int End(Range range) { return range.Start + range.Length; } static void Main() { if (End(new Range(1, 2)) != 3) throw new System.Exception(); } }";
        var solution = ProjectWithUnknownLibrary(Program);

        var result = await ExtractAsync(solution, "Program.cs", "range.Start + range.Length", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // The project uses a library whose code can't be read, but the library gets at most a copy of each of these structs, or of a part of it.
    [Theory]
    [InlineData("readonly record struct Point(int X);")]
    [InlineData("struct Point { public int X; }")]
    [InlineData("struct Point { public int X; public int Y { get; set; } public static int Count = 1; public const int Most = 2; }")]
    [InlineData("struct Point { public int X { get; } public string Name { get; init; } public System.DateTime? Time; public System.DayOfWeek Day; }")]
    [InlineData("struct Point { public int X; public Size Size; } record struct Size(int Width) { public int Height { get; set; } = 1; }")]
    [InlineData("struct Point { public int X; public class Reader { public int Read(Point point) => point.X; } }")]
    [InlineData("struct Point { public int X; public System.Collections.Immutable.ImmutableArray<Point> Next; }")]
    [InlineData("partial struct Point { public int X; } partial struct Point { public int Y; }")]
    [InlineData("struct Point { public int X; public void Show() { } }")]
    [InlineData("struct Point { public int X; public int Show() => Library.Copy(X); }")]
    [InlineData("struct Point { public int X; public static int Show(in Point point) => Library.Keep(in point.X); }")]
    [InlineData("struct Point { public int X; public Point(int x) : this() { X = x; } }")]
    [InlineData("struct Point(int x) { int copied = x; public readonly int X => x; }")]
    [InlineData("struct Point { public readonly int X { get { return Library.Copy(1); } } }")]
    [InlineData("struct Point { public int X; public int Size { get; set => field = System.Math.Abs(value); } }")]
    [InlineData("struct Point { public int X; public int this[int index] => X + index; }")]
    [InlineData("struct Point { public int X; public static Point operator -(Point point) => new Point { X = -point.X }; }")]
    [InlineData("struct Point { public int X; public static implicit operator int(Point point) => point.X; }")]
    [InlineData("readonly record struct Point(int X) { private bool PrintMembers(System.Text.StringBuilder builder) { builder.Append(X); return true; } }")]
    [InlineData("partial struct Point { public readonly partial int X { get; } } partial struct Point { public readonly partial int X { get => 1; } }")]
    [InlineData("struct Point { public int X; public int Count(int depth) => depth == 0 ? X : Sum(depth - 1); int Sum(int depth) => Count(depth) + X; }")]
    [InlineData("struct Point { public int X; public Size Size; public int Show() => Size.Show(); } struct Size { int width; public int Show() => width++; }")]
    [InlineData("struct Point : System.IEquatable<Point> { public int X; public bool Equals(Point other) => other.X == X; public override bool Equals(object other) => other is Point point && Equals(point); public override int GetHashCode() => X.GetHashCode(); }")]
    [InlineData("struct Point : System.IFormattable { public int X; string System.IFormattable.ToString(string format, System.IFormatProvider provider) => $\"{X}\"; }")]
    [InlineData("struct Point { public int X; public int Show() { int copied = X; return Library.Keep(in copied); } }")]
    public async Task ExtractsAReadOfAStructThatTheUnknownLibraryGetsNoReferenceTo(string declaration)
    {
        var result = await ExtractReadOfPointAsync(declaration);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
    }

    // Each of these structs has code that could give the library a pointer to it, or that is not known not to, or a field of a type that may have such code.
    [Theory]
    [InlineData("struct Point { public int X; public int Show() => Library.Keep(in X); }")]
    [InlineData("struct Point { public int X; public int Show() => Library.Keep(X); }")]
    [InlineData("struct Point { public int X; public Point(int x) { X = x; Library.Keep(in X); } }")]
    [InlineData("struct Point(int x) { public int X = Library.Keep(in x); public int Y => x; }")]
    [InlineData("struct Point { public readonly int X { get { return Library.Keep(in field); } } }")]
    [InlineData("struct Point { int x; public readonly int X => Library.Keep(in x); }")]
    [InlineData("struct Point { public int X; public int Show() => Show(ref this); static int Show(ref Point point) => Library.Keep(in point.X); }")]
    [InlineData("struct Point { public int X; [System.Diagnostics.CodeAnalysis.UnscopedRef] public ref Point Self => ref this; public int Show() => Library.Keep(in Self.X); }")]
    [InlineData("struct Point { public int X; public int Show() { return Keep(); } public unsafe int Keep() => 1; }")]
    [InlineData("struct Point { public readonly extern int X { get; } }")]
    [InlineData("struct Point { public int X; public int this[int index] => Library.Keep(in X); }")]
    [InlineData("struct Point { public int X; public int this[int index] { get { return Library.Keep(in X); } } }")]
    [InlineData("struct Point { public int X; public event System.Action Changed; }")]
    [InlineData("struct Point { public int X; public event System.Action Changed { add { } remove { } } }")]
    [InlineData("struct Point { public int X; public void operator +=(int number) { X = Library.Keep(in X); } }")]
    [InlineData("struct Point { public int X; public int Size; private readonly bool PrintMembers(System.Text.StringBuilder builder) => Library.Keep(in Size) == 1; }")]
    [InlineData("struct Point : System.IFormattable { public int X; string System.IFormattable.ToString(string format, System.IFormatProvider provider) => $\"{Library.Keep(in X)}\"; }")]
    [InlineData("struct Point { public int X { [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)] get; } }")]
    [InlineData("partial struct Point { public readonly partial int X { get; } } partial struct Point { public readonly partial int X { get => Library.Keep(in field); } }")]
    [InlineData("struct Point { public int X; public void Show() {\n#if NATIVE\n Library.Keep(in X);\n#endif\n } }")]
    [InlineData("struct Point { public int X;\n#if NATIVE\n public void Show() { }\n#endif\n }")]
    [InlineData("[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)] struct Point { [System.Runtime.InteropServices.FieldOffset(0)] public int X; }")]
    [InlineData("unsafe struct Point { public int X; public int* Next; }")]
    [InlineData("unsafe struct Point { public int X; public fixed int Numbers[2]; }")]
    [InlineData("struct Point { public int X; public Range Range; }")]
    [InlineData("struct Point { public int X; public Range? Range; }")]
    [InlineData("struct Point { public int X; public Size Size; } struct Size { public Range Range; }")]
    public async Task RefusesAReadOfAStructThatTheUnknownLibraryMayGetAReferenceTo(string declaration)
    {
        var result = await ExtractReadOfPointAsync(declaration);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // The compiler doesn't say that a collection expression calls the extension, which may keep the struct that it gets by `ref`.
    [Theory]
    [InlineData("static int Next() { Bag bag = [1]; return bag.X + 1; }", "bag.X + 1")]
    [InlineData("static int Next(Holder holder) { return holder.X + 1; }", "holder.X + 1")]
    public async Task RefusesAReadOfAStructThatACollectionExpressionMayFillInPlace(string method, string selected)
    {
        const string Declarations = """
            struct Bag : System.Collections.IEnumerable { public int X; public Bag() { } public System.Collections.IEnumerator GetEnumerator() => null; }
            struct Holder { public int X; public Bag Bag; public void Fill() => Bag = [1]; }
            static class Extensions { public static void Add(this ref Bag bag, int number) => Library.Keep(in bag.X); }
            """;
        var solution = ProjectWithUnknownLibrary($"{Declarations} class Program {{ {method} static void Main() {{ }} }}");

        var result = await ExtractAsync(solution, "Program.cs", selected, "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // In another configuration, a part of the struct in another file has code that this one leaves out.
    [Fact]
    public async Task RefusesAReadOfAStructWithAPartThatThisConfigurationLeavesOut()
    {
        var solution = AddDocument(ProjectWithUnknownLibrary(ReadOfPoint("partial struct Point { public int X; }")), "Native.cs", "#if NATIVE\npartial struct Point { public void Show() { } }\n#endif");

        var result = await ExtractAsync(solution, "Program.cs", "point.X + 1", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.PreprocessorRegion, Assert.Single(result.Reasons).Code);
    }

    // The part with the code is not in any file the user sees.
    [Fact]
    public async Task RefusesAReadOfAStructWithAGeneratedPartThatHasCode()
    {
        var solution = ProjectWithGenerator("Generated.txt", "partial struct Point { public unsafe void Show() { fixed (int* kept = &X) { } } }");
        solution = AddDocument(solution, "Program.cs", ReadOfPoint("partial struct Point { public int X; }"));
        solution = solution.WithProjectCompilationOptions(solution.ProjectIds.Single(), new CSharpCompilationOptions(OutputKind.ConsoleApplication, allowUnsafe: true));

        var result = await ExtractAsync(solution, "Program.cs", "point.X + 1", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    [Theory]
    [InlineData("public struct Point { public int X; }", RefactoringStatus.Success)]
    [InlineData("public struct Point { public int X; public int Show() => X; }", RefactoringStatus.Success)]
    [InlineData("public struct Point { public int X; public int Show() => Pointers.Keep(in X); }", RefactoringStatus.Refused)]
    public async Task LooksAtTheCodeOfAStructOfAnotherProject(string declaration, RefactoringStatus expected)
    {
        var solution = TestWorkspace.CreateSolution(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Lib/Point.cs"] = declaration + " static unsafe class Pointers { public static int Keep(in int number) => number; }",
                ["App/Program.cs"] = ReadOfPoint(string.Empty),
            },
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["Lib"] = [], ["App"] = ["Lib"] });
        var document = solution.Projects.Single(project => project.Name == "App").Documents.Single();
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var selected = "point.X + 1";

        var result = await ExtractMethodRefactoring.ExtractAsync(solution, document.Id, new TextSpan(text.IndexOf(selected, StringComparison.Ordinal), selected.Length), "Sum", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(expected, result.Status);
    }

    // The call runs a generated method instead, which gets the variable by reference and keeps a pointer to it.
    [Theory]
    [InlineData("Point point = new Point { X = 1 }; int text = point.ToString().Length;", "point.X + 1", "ToString", "string Kept(this ref Point point) { fixed (int* kept = &point.X) return null; }")]
    [InlineData("System.DateTime day = default; var next = day.AddDays(1);", "day.Day + 1", "AddDays", "System.DateTime Kept(this ref System.DateTime day, double days) { fixed (System.DateTime* kept = &day) return default; }")]
    [InlineData("int number = 1; System.Threading.Interlocked.Increment(ref number);", "number + 1", "Increment", "int Kept(ref int number) { fixed (int* kept = &number) return 1; }")]
    [InlineData("int.TryParse(\"1\", out int number);", "number + 1", "TryParse", "bool Kept(string text, out int number) { number = 1; fixed (int* kept = &number) return true; }")]
    public async Task RefusesAVariableThatAnInterceptorGetsByReference(string before, string selected, string intercepted, string interceptor)
    {
        var solution = ProjectWithInterceptor(intercepted, interceptor, $"struct Point {{ public int X; }} class Program {{ static void Main() {{ {before} int sum = {selected}; System.Console.WriteLine(sum); }} }}");

        var result = await ExtractAsync(solution, "Program.cs", selected, "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // The library has no unsafe code, but its structs give a reference to themselves to code of the caller, which has.
    [Theory]
    [InlineData("static int Next(Meter meter) { return meter.X + 1; }", "meter.X + 1")]
    [InlineData("static int Next(Gauge<Keeper> gauge) { return gauge.X + 1; }", "gauge.X + 1")]
    [InlineData("static int Next(Dial dial) { return dial.X + 1; }", "dial.X + 1")]
    [InlineData("static int Next(Label label) { return label.X + 1; }", "label.X + 1")]
    [InlineData("static int Next((Label Label, int X) pair) { return pair.X + 1; }", "pair.X + 1")]
    [InlineData("struct Holder { public Meter Meter; public int X; public void Show() => Meter.Show(); } static int Next(Holder holder) { return holder.X + 1; }", "holder.X + 1")]
    [InlineData("struct Holder { public Gauge<Keeper> Gauge; public int X; } static int Next(Holder holder) { return holder.X + 1; }", "holder.X + 1")]
    [InlineData("struct Holder { public Meter Meter; public Holder(IKeeper keeper) { Meter = new Meter { Keeper = keeper }; Meter.Show(); } } static Holder Next(IKeeper keeper) { var holder = new Holder(keeper); return holder; }", "new Holder(keeper)")]
    public async Task RefusesAStructOfASafeLibraryThatGivesAReferenceToItselfToCodeOfTheCaller(string members, string selected)
    {
        var result = await ExtractBesideSafeLibraryAsync(members, selected);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // The members of this one only copy it.
    [Theory]
    [InlineData("static int Next(Size size) { return size.X + size.Twice(); }", "size.X + size.Twice()")]
    [InlineData("struct Holder { public Size Size; public readonly int Show() => Size.Twice(); } static int Next(Holder holder) { return holder.Show() + 1; }", "holder.Show() + 1")]
    public async Task ExtractsAReadOfAStructOfASafeLibraryThatOnlyCopiesItself(string members, string selected)
    {
        var result = await ExtractBesideSafeLibraryAsync(members, selected);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
    }

    // `Show` only calls an empty method, but a generated one that keeps a pointer to the struct runs instead.
    [Fact]
    public async Task RefusesAReadOfAStructWhoseMemberCallsAnInterceptedMethod()
    {
        var solution = ProjectWithInterceptor("Touch", "void Kept(this ref Point point) { fixed (int* kept = &point.X) { } }", ReadOfPoint("struct Point { public int X; public void Touch() { } public void Show() => Touch(); }"));

        var result = await ExtractAsync(solution, "Program.cs", "point.X + 1", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // The directives belong to the type before the struct, and only what is in the body differs, which makes no other difference.
    [Theory]
    [InlineData("partial struct Point { public void Show() { Library.Keep(in X); } }", "partial struct Point { public void Show() { } }")]
    [InlineData("partial struct Point { public int Y { get => Library.Keep(in X); } }", "partial struct Point { public int Y { get; } }")]
    public async Task RefusesAReadOfAStructWhoseMembersHaveOtherCodeInAnotherConfiguration(string there, string here)
    {
        var solution = AddDocument(ProjectWithUnknownLibrary(ReadOfPoint("partial struct Point { public int X; }")), "Native.cs", $"#if NATIVE\nclass Marker;\n{there}\n#else\nclass Marker;\n{here}\n#endif");

        var result = await ExtractAsync(solution, "Program.cs", "point.X + 1", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // Another member of the file differs, and the struct is the same in every configuration.
    [Fact]
    public async Task ExtractsAReadOfAStructInAFileWithConditionalCodeElsewhere()
    {
        var solution = AddDocument(ProjectWithUnknownLibrary(ReadOfPoint("partial struct Point { public int X; }")), "Native.cs", "partial struct Point { public int Show() => X; }\nclass Other { void Log() {\n#if NATIVE\n System.Console.WriteLine();\n#endif\n } }");

        var result = await ExtractAsync(solution, "Program.cs", "point.X + 1", "Sum");

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
    }

    // The project of the selection doesn't reference the one that declares `Size`, so the compiler has no type for the field there, though `point.X` compiles.
    [Fact]
    public async Task RefusesAReadOfAStructWithAFieldOfATypeThatTheProjectDoesNotReference()
    {
        var solution = TestWorkspace.CreateSolution(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Base/Size.cs"] = "public struct Size { public int X; public int Show() => Pointers.Keep(in X); } static unsafe class Pointers { public static int Keep(in int number) => number; }",
                ["Lib/Point.cs"] = "public struct Point { public int X; public Size Size; }",
                ["App/Program.cs"] = ReadOfPoint(string.Empty),
            },
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["Base"] = [], ["Lib"] = ["Base"], ["App"] = ["Lib"] });

        var result = await ExtractAsync(solution.Projects.Single(project => project.Name == "App").Documents.Single(), "point.X + 1", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // The value of the field can be a struct of any project, whose `ToString` the one of the record calls in place.
    [Fact]
    public async Task RefusesAReadOfAStructWithAFieldOfATypeParameter()
    {
        var solution = ProjectWithUnknownLibrary("record struct Point<T>(int X, T Label); class Program { static int Next<T>(Point<T> point) { return point.X + 1; } static void Main() { Next(new Point<int>(1, 2)); } }");

        var result = await ExtractAsync(solution, "Program.cs", "point.X + 1", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    // The fields of `Point<int>` have types without end, so they can't all be looked at.
    [Fact]
    public async Task RefusesAReadOfAStructWhoseFieldsHaveEverLongerTypes()
    {
        var solution = ProjectWithUnknownLibrary("struct Point<T> { public int X; public System.Collections.Immutable.ImmutableArray<Point<Point<T>>> Next; } class Program { static int Next(Point<int> point) { return point.X + 1; } static void Main() { } }");

        var result = await ExtractAsync(solution, "Program.cs", "point.X + 1", "Sum");

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.Equal(RefusalCodes.RefOrPointerAcrossBoundary, Assert.Single(result.Reasons).Code);
    }

    /// <summary>A project with a source generator that intercepts the calls of a method.</summary>
    /// <param name="interceptor">The method that runs instead, without its modifiers.</param>
    static Solution ProjectWithInterceptor(string intercepted, string interceptor, string program)
    {
        var solution = AddDocument(ProjectWithGenerator(intercepted + InterceptingSourceGenerator.Extension, "public static unsafe " + interceptor), "Program.cs", program);
        var project = solution.Projects.Single();
        return solution
            .WithProjectParseOptions(project.Id, ((CSharpParseOptions)project.ParseOptions!).WithFeatures([new("InterceptorsNamespaces", "Intercepting")]))
            .WithProjectCompilationOptions(project.Id, new CSharpCompilationOptions(OutputKind.ConsoleApplication, allowUnsafe: true));
    }

    /// <summary>Extracts in a class with an implementation of <c>IKeeper</c> that can keep a pointer, in a project that uses one without unsafe code.</summary>
    static async Task<RefactoringResult> ExtractBesideSafeLibraryAsync(string members, string selected)
    {
        var solution = TestWorkspace.CreateSolution(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Lib/Meters.cs"] = """
                    public interface IKeeper { void Keep(ref int number); }
                    public interface IStaticKeeper { static abstract void Keep(ref int number); }
                    public delegate void Keep(ref int number);
                    public struct Meter { public int X; public IKeeper Keeper; public void Show() => Keeper.Keep(ref X); }
                    public struct Gauge<T> where T : IStaticKeeper { public int X; public void Show() => T.Keep(ref X); }
                    public struct Dial { public int X; public Keep Keep; public void Show() => Keep(ref X); }
                    public struct Label { public int X; public IKeeper Keeper; public override string ToString() { Keeper.Keep(ref X); return ""; } }
                    public struct Size { public int X; public readonly int Twice() => X * 2; }
                    """,
                ["App/Program.cs"] = $$"""
                    unsafe class Keeper : IKeeper, IStaticKeeper
                    {
                        static int* kept;
                        void IKeeper.Keep(ref int number) { fixed (int* address = &number) kept = address; }
                        static void IStaticKeeper.Keep(ref int number) { fixed (int* address = &number) kept = address; }
                    }
                    class Program { {{members}} static void Main() { } }
                    """,
            },
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["Lib"] = [], ["App"] = ["Lib"] });
        return await ExtractAsync(solution.Projects.Single(project => project.Name == "App").Documents.Single(), selected, "Extracted");
    }

    static Task<RefactoringResult> ExtractReadOfPointAsync(string declaration)
        => ExtractAsync(ProjectWithUnknownLibrary(ReadOfPoint(declaration)), "Program.cs", "point.X + 1", "Sum");

    static string ReadOfPoint(string declaration) => declaration + "\nclass Program { static int Next(Point point) { return point.X + 1; } static void Main() { } }";

    /// <summary>A project with a reference to a compiled library that declares a struct <c>Range</c>, and a class <c>Library</c> that gets a number by value or by reference.</summary>
    static Solution ProjectWithUnknownLibrary(string program)
    {
        var library = CSharpCompilation.Create(
            "Library",
            [CSharpSyntaxTree.ParseText("public readonly struct Range(int start, int length) { public int Start => start; public int Length => length; } public static class Library { public static int Copy(int number) => number; public static int Keep(in int number) => number; }", ProgramRunner.ParseOptions, cancellationToken: TestContext.Current.CancellationToken)],
            ProgramRunner.References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var image = new MemoryStream();
        Assert.True(library.Emit(image, cancellationToken: TestContext.Current.CancellationToken).Success);
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = program });
        return solution.AddMetadataReference(solution.ProjectIds.Single(), MetadataReference.CreateFromImage(image.ToArray()));
    }

    static Solution WarningsAsErrors(string program)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = program });
        var project = solution.Projects.Single();
        return solution.WithProjectCompilationOptions(project.Id, project.CompilationOptions!.WithGeneralDiagnosticOption(ReportDiagnostic.Error));
    }

    static async Task<RefactoringResult> ExtractFromSharedFileAsync(params string[] usingsOfProjects)
    {
        const string Shared = "static class Order { public static Number Tax(Number amount) { var tax = amount / 4; return tax; } }";
        var solution = new AdhocWorkspace().CurrentSolution;
        foreach (var usings in usingsOfProjects)
        {
            var project = ProjectId.CreateNewId();
            solution = solution
                .AddProject(ProjectInfo.Create(project, VersionStamp.Create(), "Lib" + solution.ProjectIds.Count, "Lib" + solution.ProjectIds.Count, LanguageNames.CSharp, compilationOptions: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary), parseOptions: ProgramRunner.ParseOptions, metadataReferences: ProgramRunner.References))
                .AddDocument(DocumentId.CreateNewId(project), "Usings.cs", usings)
                .AddDocument(DocumentId.CreateNewId(project), "Shared.cs", SourceText.From(Shared), filePath: "/src/Shared.cs");
        }

        return await ExtractAsync(solution, "Shared.cs", "amount / 4", "Quarter");
    }

    static async Task<RefactoringResult> ExtractAsync(Solution solution, string file, string selected, string newName) => await ExtractAsync(solution.Projects.First().Documents.Single(document => document.Name == file), selected, newName);

    static async Task<RefactoringResult> ExtractAsync(Document document, string selected, string newName)
    {
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var selection = new TextSpan(text.IndexOf(selected, StringComparison.Ordinal), selected.Length);
        return await ExtractMethodRefactoring.ExtractAsync(document.Project.Solution, document.Id, selection, newName, cancellationToken: TestContext.Current.CancellationToken);
    }
}
