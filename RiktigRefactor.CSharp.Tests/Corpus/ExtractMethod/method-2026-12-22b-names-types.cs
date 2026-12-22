// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
using System.Collections.Generic;
using N1;
using N2;
using Alias = System.Collections.Generic.List<(int a, string? b)>;
namespace N1 { public class Foo { public virtual string Id() => "N1.Foo"; } public static class Mk { public static Foo Make() => new Foo(); } }
namespace N2 { public class Foo { public string Id() => "N2.Foo"; } }
class Outer<T>
{
    public class Inner<U> { public T? t; public U? u; public string Id() => typeof(T).Name + typeof(U).Name; }
    public class Foo : N1.Foo { public new string Id() => "Outer.Foo"; }
    public string Run(N1.Foo g)
    {
        var x = N1.Mk.Make();
        var inner = new Inner<int[]>();
        return /*[a*/x.Id() + inner.Id() + g.Id()/*]a*/;
    }
}
unsafe class P
{
    private class Priv { public int v = 3; }
    static void Main()
    {
        Console.WriteLine(new Outer<string>().Run(new N1.Foo()));
        Alias al = new() { (1, "x") };
        Console.WriteLine(/*[b*/al[0].a + al.Count/*]b*/);
        var p = new Priv();
        Dictionary<string, List<Priv?>?> d = new() { ["k"] = new() { p } };
        Console.WriteLine(/*[c*/d["k"]![0]!.v + p.v/*]c*/);
        int*[] ptrs = new int*[2];
        Console.WriteLine(/*[d*/ptrs.Length/*]d*/);
        delegate*<int, int>[] fps = new delegate*<int, int>[1];
        Console.WriteLine(/*[e*/fps.Length/*]e*/);
        (int, (string x, long y), int, int, int, int, int, int z) big = (1, ("s", 2L), 3, 4, 5, 6, 7, 8);
        Console.WriteLine(/*[f*/big.z + big.Item2.y/*]f*/);
        var anon = new[] { new { A = 1 } };
        var fn = (ref int q) => q++;
        nint ni = 5; int k = 0;
        Console.WriteLine(/*[g*/anon.Length + ni/*]g*/ + fn(ref k));
    }
}
