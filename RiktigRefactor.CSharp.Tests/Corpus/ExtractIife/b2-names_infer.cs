// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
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
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
// ATTACK z -
// ATTACK aa -
// ATTACK ab -
// ATTACK ac -
class C { public int Count = 3; public List<int> L = new(); public int P { get; set; } }
class P {
    static int F() => 1;
    static void Main() {
        var a = new C(); var d = new Dictionary<string, int>();
        var t = (/*[a*/a.Count/*]a*/, 1); Console.WriteLine(t.Count);
        var an = new { /*[b*/a.Count/*]b*/ }; Console.WriteLine(an.Count);
        var c2 = new C { /*[c*/P = F()/*]c*/ }; Console.WriteLine(c2.P);
        var an2 = new { /*[d*/Q = F()/*]d*/ };
        var d2 = new Dictionary<string, int> { /*[e*/["a"] = F()/*]e*/ }; Console.WriteLine(d2["a"]);
        var c3 = new C { L = { /*[f*/F()/*]f*/ } }; Console.WriteLine(c3.L.Count);
        var c4 = new C { /*[g*/L = { 1 }/*]g*/ };
        var r = new R(1) with { /*[i*/X = F()/*]i*/ }; Console.WriteLine(r);
        var l = new List<int> { /*[j*/1, 2/*]j*/ };
        var d3 = new Dictionary<string, int> { /*[k*/{ "a", 1 }/*]k*/ };
        var d4 = new Dictionary<string, int> { { /*[l*/"a"/*]l*/, 1 } }; Console.WriteLine(d4.Count);
        int[] ar = /*[m*/{ 1, 2 }/*]m*/;
        var ar2 = new int[/*[n*/2/*]n*/] { 1, 2 }; Console.WriteLine(ar2.Length);
        var l2 = new List<byte> { /*[o*/1/*]o*/ };
        var s = $"{F(),/*[p*/5/*]p*/}"; Console.WriteLine(s);
        var s2 = $"{F():/*[q*/D3/*]q*/}";
        Console.WriteLine(F() is /*[r*/1/*]r*/);
        Console.WriteLine(F() switch { /*[s*/1/*]s*/ => "one", _ => "x" });
        switch (F()) { case /*[t*/1/*]t*/: Console.WriteLine("c1"); break; }
        M(/*[u*/y: F()/*]u*/); M(y: /*[v*/F()/*]v*/);
        Console.WriteLine(a is { Count: /*[w*/3/*]w*/ });
        Console.WriteLine(a is { /*[x*/Count/*]x*/: 3 });
        Console.WriteLine(a is /*[y*/{ Count: 3 }/*]y*/);
        var an3 = new { A = /*[z*/F()/*]z*/ }; Console.WriteLine(an3);
        var an4 = /*[aa*/new { A = 1 }/*]aa*/;
        var an5 = new[] { an3 }; var cnt = /*[ab*/an5.Length/*]ab*/;
        var an6 = /*[ac*/an5.Select(v => v.A).First()/*]ac*/; Console.WriteLine(an6);
    }
    static void M(int y) { }
}
record R(int X);
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
