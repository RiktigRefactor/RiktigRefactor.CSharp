// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
struct M { public int v; public override string ToString() => "M" + v++; public override int GetHashCode() => v++; }
struct RO { public int v; public readonly int Sneak() => Unsafe.AsRef(in this).v++; public readonly int P => Unsafe.AsRef(in v)++; }
class P
{
    static void Main()
    {
        (M, int) t = default;
        Console.WriteLine(/*[a*/t.ToString()/*]a*/);
        Console.WriteLine(/*[b*/t.GetHashCode() * 0/*]b*/);
        Console.WriteLine(t.Item1.v);
        var list = new List<int> { 1, 2 };
        var e = list.GetEnumerator();
        /*[c*/e.MoveNext();/*]c*/
        Console.WriteLine(e.Current);
        Console.WriteLine(/*[d*/e.MoveNext()/*]d*/);
        Console.WriteLine(e.Current);
        RO ro = default;
        Console.WriteLine(/*[e*/ro.Sneak()/*]e*/);
        Console.WriteLine(/*[f*/ro.P/*]f*/);
        Console.WriteLine(ro.v);
        var bv = new BitVector32(0);
        /*[g*/bv[1] = true;/*]g*/
        Console.WriteLine(bv.Data);
        HashCode hc = default;
        /*[h*/hc.Add(1);/*]h*/
        Console.WriteLine(hc.ToHashCode() == HashCode.Combine(1));
        KeyValuePair<M, int> kv = default;
        Console.WriteLine(/*[i*/kv.ToString()/*]i*/ + kv.Key.v);
    }
}
