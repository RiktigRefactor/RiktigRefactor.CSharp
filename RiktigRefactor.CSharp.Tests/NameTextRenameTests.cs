using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Renames that change a string that <c>nameof</c>, <c>[CallerMemberName]</c> or <c>[CallerArgumentExpression]</c> makes of a name.</summary>
public class NameTextRenameTests
{
    const string Helpers = """
        using System;
        using System.Collections.Generic;
        using System.ComponentModel;
        using System.Diagnostics;
        using System.Diagnostics.CodeAnalysis;
        using System.Reflection;
        using System.Runtime.CompilerServices;
        static class Helper
        {
            public static string Caller([CallerMemberName] string name = "") => name;
            public static void Check(object? value, [CallerArgumentExpression(nameof(value))] string? name = null) => ArgumentNullException.ThrowIfNull(value, name);
        }
        class WorkspaceException(string message) : Exception(message);
        class ColumnAttribute([CallerMemberName] string name = "") : Attribute { public string Name => name; }
        [AttributeUsage(AttributeTargets.All)] class KeyAttribute(string name) : Attribute { public string Name => name; }

        """;

    /// <summary>Gets uses that must be refused; <c>/*|*/</c> is before the name, which is renamed to <c>Sum</c>.</summary>
    public static TheoryData<string> MayBeData { get; } =
    [
        "class P { public int /*|*/Total; Dictionary<string, int> Json() => new() { [nameof(Total)] = Total }; }",
        "class P { public int /*|*/Total; string Key = nameof(Total); }",
        "class P { public int /*|*/Total; const string Key = nameof(Total); }",
        "class P { public int /*|*/Total; string Key() => nameof(Total); }",
        "class P { public int /*|*/Total; bool Is(string key) => key == nameof(Total); }",
        "class P { public int /*|*/Total; bool Is(string key) => key is nameof(Total); }",
        "class P { public int /*|*/Total; void Set(string key) { switch (key) { case nameof(Total): break; } } }",
        "class P { public int /*|*/Total; string Text() => $\"{nameof(Total)}={Total}\"; }",
        "class P { public int /*|*/Total; void Log() => Console.WriteLine(nameof(Total)); }",
        "class P { public int /*|*/Total; void Log(string key = nameof(Total)) { } }",
        "class P { [Key(nameof(Total))] public int /*|*/Total; }",
        "class P { [Column] public int /*|*/Total { get; set; } }",
        "class P { [Column] public event Action? /*|*/Total; void Raise() => Total?.Invoke(); }",
        "record P([property: Column] int /*|*/Total);",
        "class P { public string /*|*/Total => Helper.Caller(); }",
        "class P { void M(object /*|*/total) => Helper.Check(total); }",
        "class P { void M(object /*|*/total) => throw new WorkspaceException(nameof(total)); }",
        "class P { void M(object /*|*/total) => throw new WorkspaceException($\"{nameof(total)} is wrong.\"); }",
        "class P { void M(object /*|*/total) => throw new Exception(string.Concat(nameof(total), \" is wrong.\")); }",
        "class P { void M(object /*|*/total) => ArgumentNullException.ThrowIfNull((object?)null, \"the \" + nameof(total)); }",
        "class P { void M(object /*|*/total) => new Exception().Data[nameof(total)] = 1; }",
        "class P { void M(object /*|*/total) => ArgumentOutOfRangeException.ThrowIfEqual(nameof(total), \"total\"); }",
        "class P { public int /*|*/Total { get; set; } object? M(Type type) => type.GetProperty(nameof(Total)); }",
        "class P { public int /*|*/Total { get; set; } object? M() => GetType().GetProperty(nameof(Total)); }",
        "class P { public int /*|*/Total { get; set; } object? M() => typeof(Q).GetProperty(nameof(Total)); } class Q { public int Total { get; set; } }",
        "class B { public int Total { get; set; } } class P : B { public new int /*|*/Total { get; set; } object? M() => typeof(P).GetProperty(nameof(Total)); }",
        "class B { public int Sum { get; set; } } class P : B { public int /*|*/Total { get; set; } object? M() => typeof(P).GetProperty(nameof(Total)); }",
        "class P { int /*|*/Total { get; set; } object? M() => typeof(P).GetProperty(nameof(Total)); }",
        "class P { public int /*|*/Total { get; set; } object? M(BindingFlags flags) => typeof(P).GetProperty(nameof(Total), flags); }",
        "class P { public int /*|*/Total { get; set; } object? M() => typeof(P).GetProperty(nameof(Total), BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance); }",
        "class P { public int /*|*/Total { get; set; } object? M() => typeof(P).GetField(nameof(Total)); }",
        "class P {\n public string /*|*/Total {\n get {\n#if OTHER\nreturn Helper.Caller();\n#endif\nreturn \"\"; } } }",
    ];

    /// <summary>Gets uses that are known not to be data.</summary>
    public static TheoryData<string> IsNotData { get; } =
    [
        "class P { void M(object /*|*/total) => throw new ArgumentNullException(nameof(total)); }",
        "class P { void M(object /*|*/total) => throw new ArgumentException(\"Wrong.\", paramName: nameof(total)); }",
        "class P { void M(int /*|*/total) => throw new ArgumentException($\"{nameof(total)} is {total}.\"); }",
        "class P { void M(int /*|*/total) => throw new ArgumentException(\"The \" + nameof(total) + \" is \" + total); }",
        "class P { void M(object /*|*/total) => ArgumentNullException.ThrowIfNull(total); }",
        "class P { void M(string /*|*/total) => ArgumentException.ThrowIfNullOrEmpty(total, nameof(total)); }",
        "class P { void M(object /*|*/total) => Debug.Assert(total is not null); }",
        "class E(object /*|*/total) : ArgumentException(\"Wrong.\", nameof(total)) { public object Total => total; }",
        "class P { string? /*|*/total; [MemberNotNull(nameof(total))] void Fill() => total = \"\"; }",
        "class P { [return: NotNullIfNotNull(nameof(total))] string? M(string? /*|*/total) => total; }",
        "class P { static void M(object value, [CallerArgumentExpression(nameof(value))] string text = \"\") { } static void N(object /*|*/total, [CallerArgumentExpression(nameof(total))] string text = \"\") => M(1); }",
        "[DebuggerDisplay(\"{\" + nameof(Total) + \"}\")] class P { public int /*|*/Total; }",
        "[DefaultProperty(nameof(Total))] class P { public int /*|*/Total { get; set; } }",
        "class P { public int /*|*/Total { get; set; } object? M() => typeof(P).GetProperty(nameof(Total)); }",
        "class P<T> { public int /*|*/Total { get; set; } object? M() => typeof(P<int>).GetProperty(nameof(P<int>.Total)); }",
        "class P { int /*|*/total; object? M() => typeof(P).GetField(nameof(total), BindingFlags.NonPublic | BindingFlags.Instance); }",
        "class B { public virtual int Total { get; set; } } class P : B { public override int /*|*/Total { get; set; } object? M() => typeof(P).GetProperty(nameof(Total)); }",
        "class P { static void Log(string text, [CallerMemberName] string /*|*/total = \"\") { } void M() => Log(\"a\"); }",
    ];

    [Theory]
    [MemberData(nameof(MayBeData))]
    public async Task AStringThatMayBeDataNeedsTheOption(string source)
    {
        var refused = await RenameAsync(source, allowNameTextChanges: false);
        var allowed = await RenameAsync(source, allowNameTextChanges: true);

        Assert.Equal([RefusalCodes.NameMayBeData], refused.Reasons.Select(reason => reason.Code).Distinct());
        Assert.All(refused.Reasons, reason => Assert.Contains("--allow-name-text-changes", reason.Suggestion, StringComparison.Ordinal));
        Assert.Equal(RefactoringStatus.Success, allowed.Status);
        Assert.Equal(refused.Reasons.Select(reason => reason.Location), allowed.Warnings.Where(warning => warning.Code == WarningCodes.NameTextChanged).Select(warning => warning.Location));
    }

    [Theory]
    [MemberData(nameof(IsNotData))]
    public async Task AStringThatIsNotDataNeedsNothing(string source)
    {
        var result = await RenameAsync(source, allowNameTextChanges: false);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.DoesNotContain(result.Warnings, warning => warning.Code == WarningCodes.NameTextChanged);
    }

    [Theory]
    [InlineData("class P { public const string /*|*/Total = \"x\"; [Conditional(nameof(Total))] public static void Log() { } }")]
    [InlineData("class P { static void /*|*/Total() { } [System.Runtime.InteropServices.DllImport(\"c\", EntryPoint = nameof(Total))] static extern void Other(); }")]
    public async Task AStringThatTheCompilerOrRuntimeActsOnIsRefusedWithTheOptionToo(string source)
    {
        var result = await RenameAsync(source, allowNameTextChanges: true);

        Assert.Equal(RefusalCodes.StringNamesSymbol, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task TheRefusalNamesEachUse()
    {
        var result = await RenameAsync("class P { public int /*|*/Total; string A = nameof(Total); string B = nameof(Total); string C() => throw new Exception(nameof(Total)); }", allowNameTextChanges: false);

        Assert.Equal(2, result.Reasons.Count);
        Assert.StartsWith("`nameof(Total)` would give \"Sum\" instead of \"Total\".", result.Reasons[0].Message, StringComparison.Ordinal);
    }

    static async Task<RefactoringResult> RenameAsync(string source, bool allowNameTextChanges)
    {
        var (files, selection) = SelectionMarkers.Strip(new Dictionary<string, string> { ["Program.cs"] = Helpers + source + " class Program { static void Main() { } }" });
        var solution = TestWorkspace.CreateSolution(files);
        return await RenameRefactoring.RenameAsync(solution, TestWorkspace.FindDocument(solution, selection.File), selection.Start, "Sum", allowNameTextChanges: allowNameTextChanges, cancellationToken: TestContext.Current.CancellationToken);
    }
}
