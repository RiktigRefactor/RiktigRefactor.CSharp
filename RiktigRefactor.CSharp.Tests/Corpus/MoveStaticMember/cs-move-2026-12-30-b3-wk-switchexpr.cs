// ATTACK a System.Runtime.CompilerServices.SwitchExpressionException --create-target
// ATTACK b System.Runtime.CompilerServices.DefaultInterpolatedStringHandler --create-target
// ATTACK c System.Runtime.CompilerServices.RuntimeHelpers --create-target
// ATTACK d System.Runtime.InteropServices.CollectionsMarshal --create-target
// ATTACK e System.Runtime.InteropServices.ImmutableCollectionsMarshal --create-target
// ATTACK f System.Environment --create-target
// ATTACK g System.Runtime.CompilerServices.Unsafe --create-target
// ATTACK h System.Runtime.CompilerServices.SwitchExpressionException2 --create-target
// ATTACK i System.Threading.Interlocked --create-target
// ATTACK j System.MemoryExtensions --create-target
using System; using System.Collections.Generic;
record R(int A);
struct V : ISpanFormattable { public string ToString(string? f, IFormatProvider? p) => "fmt"; public bool TryFormat(Span<char> d, out int c, ReadOnlySpan<char> f, IFormatProvider? p) { "try".CopyTo(d); c = 3; return true; } }
class P
{
    public static event Action? Ev;
    public static int /*@a*/F1() => 1;
    public static int /*@b*/F2() => 1;
    public static int /*@c*/F3() => 1;
    public static int /*@d*/F4() => 1;
    public static int /*@e*/F5() => 1;
    public static int /*@f*/F6() => 1;
    public static int /*@g*/F7() => 1;
    public static int /*@h*/F8() => 1;
    public static int /*@i*/F9() => 1;
    public static int /*@j*/F10() => 1;
    static IEnumerable<int> It() { yield return 1; }
    static int Sw(int x) => x switch { 1 => 2 };
    static void Main()
    {
        try { Sw(3); } catch (Exception e) { Console.WriteLine(e.GetType().FullName); }
        var v = new V(); Console.WriteLine($"a{v}b{v}");
        Console.WriteLine(new R(1)); Ev += () => { }; Ev();
        int o = 1; List<int> l = [o, o]; Console.WriteLine(l.Count);
        foreach (var i in It()) Console.WriteLine(i);
        Console.WriteLine(F1() + F2() + F3() + F4() + F5() + F6() + F7() + F8() + F9() + F10());
    }
}
