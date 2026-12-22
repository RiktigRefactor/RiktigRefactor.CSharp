// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK q -
// ATTACK r -
// ATTACK s -
using System.Runtime.CompilerServices;
[InlineArray(4)] struct Buf { private int _e; }
struct W { public Buf b; public int n; [System.Diagnostics.CodeAnalysis.UnscopedRef] public Span<int> AsSpan() => b; }
class P {
    static void Fill(Span<int> s) { for (int i = 0; i < s.Length; i++) s[i] = i + 10; }
    static int Sum(ReadOnlySpan<int> s) { int t = 0; foreach (var v in s) t += v; return t; }
    static void Main() {
        var b = new Buf();
        /*[a*/b[0] = 1;/*]a*/ Console.WriteLine(b[0]);
        /*[b*/Fill(b);/*]b*/ Console.WriteLine(b[1]);
        /*[c*/Span<int> sp = b; sp[2] = 77;/*]c*/ Console.WriteLine(b[2]);
        /*[d*/foreach (ref var e in b) e++;/*]d*/ Console.WriteLine(b[3]);
        /*[e*/b[1..][0] = 5;/*]e*/ Console.WriteLine(b[1]);
        var r = /*[f*/Sum(b)/*]f*/; Console.WriteLine(r);
        /*[g*/b[0]++;/*]g*/ Console.WriteLine(b[0]);
        var w = new W();
        /*[h*/w.AsSpan()[0] = 3;/*]h*/ Console.WriteLine(w.b[0]);
        /*[i*/Fill(w.b);/*]i*/ Console.WriteLine(w.b[1]);
        /*[j*/Fill(b[..2]);/*]j*/ Console.WriteLine(b[1]);
        Span<int> s2 = stackalloc int[2]; int[] arr = new int[2];
        /*[k*/s2[0] = 9;/*]k*/ Console.WriteLine(s2[0]);
        var r2 = /*[l*/s2[0] + s2.Length/*]l*/; Console.WriteLine(r2);
        /*[m*/Fill(arr);/*]m*/ Console.WriteLine(arr[1]);
        ReadOnlySpan<char> ros = "hello";
        var r3 = /*[n*/ros.Slice(1).ToString()/*]n*/; Console.WriteLine(r3);
        var r4 = /*[o*/ros[1..3]/*]o*/; Console.WriteLine(r4.ToString());
        /*[p*/s2 = s2.Slice(1);/*]p*/ Console.WriteLine(s2.Length);
        Console.WriteLine(/*[q*/Sum([1, 2, 3])/*]q*/);
        Console.WriteLine(/*[r*/Sum(b[..2]) + b[0]/*]r*/);
        var t = (b, 1);
        /*[s*/Fill(t.Item1);/*]s*/ Console.WriteLine(t.Item1[1]);
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
