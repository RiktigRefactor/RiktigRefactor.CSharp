// ATTACK baseeq V
// ATTACK basehash V
// ATTACK nameofx V
// ATTACK handler V
// ATTACK sbappend V
// ATTACK callerexpr V
// ATTACK spread V
// ATTACK spreadarr V
// ATTACK listcoll V
// ATTACK ienum V
// ATTACK nestcoll V
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
struct P
{
    public int N;
    public bool Same(Func<object> other)
    {
        return base.Equals(/*[baseeq*/other()/*]baseeq*/);
    }
    public string Text(Func<string> other)
    {
        return base.ToString() + /*[basehash*/other()/*]basehash*/;
    }
}
[InterpolatedStringHandler]
ref struct Quiet
{
    public Quiet(int literalLength, int formattedCount, bool enabled, out bool go) { go = enabled; }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T t) { Console.WriteLine("formatted " + t); }
}
static class Program
{
    static P V = new P { N = 1 };
    static int Tick(string s) { Console.WriteLine("tick " + s); return 1; }
    static void Log(bool enabled, [InterpolatedStringHandlerArgument("enabled")] ref Quiet q) { }
    static void Check(bool b, [CallerArgumentExpression("b")] string text = "") { Console.WriteLine(text.Length > 0); }
    static IEnumerable<int> Lazy() { Console.WriteLine("lazy"); yield return 1; }
    static void Main()
    {
        Console.WriteLine(V.Same(() => { var old = V; V = new P { N = 2 }; return old; }));
        V = new P { N = 1 };
        Console.WriteLine(V.Text(() => { V = new P { N = 2 }; return "x"; }).Length);
        var pt = (X: 1, Y: 2);
        Console.WriteLine(nameof(/*[nameofx*/pt.X/*]nameofx*/));
        Log(false, $"a{Tick("h1")}b{/*[handler*/Tick("h2")/*]handler*/}");
        var sb = new StringBuilder();
        sb.Append($"a{Tick("s1")}b{/*[sbappend*/Tick("s2")/*]sbappend*/}");
        Console.WriteLine(sb);
        Check(/*[callerexpr*/Tick("ce") > 0/*]callerexpr*/);
        int[] a1 = [.. Lazy(), /*[spread*/Tick("sp")/*]spread*/];
        int[] src = { 1, 2 };
        int Mut() { src[0] = 50; return 3; }
        int[] a2 = [.. src, /*[spreadarr*/Mut()/*]spreadarr*/];
        Console.WriteLine(a2[0]);
        List<int> l1 = [Tick("l1"), /*[listcoll*/Tick("l2")/*]listcoll*/];
        IEnumerable<int> e1 = [Tick("e1"), /*[ienum*/Tick("e2")/*]ienum*/];
        int[][] j1 = [[Tick("j1")], [/*[nestcoll*/Tick("j2")/*]nestcoll*/]];
    }
}
