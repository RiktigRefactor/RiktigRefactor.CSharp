// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK r -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK x -
struct S { public int x; public void Inc() => x++; }
class P {
    static void Bump(ref int v) => v += 9;
    static void Main() {
        var fs = new List<Func<int>>(); int[] xs = { 1, 2, 3 };
        for (int i = 0; i < 3; i++) { /*[a*/fs.Add(() => i);/*]a*/ }
        foreach (var f in fs) Console.Write(f()); Console.WriteLine();
        fs.Clear();
        foreach (var v in xs) { /*[b*/fs.Add(() => v);/*]b*/ }
        foreach (var f in fs) Console.Write(f()); Console.WriteLine();
        int a = 1; IEnumerable<int> q = null!;
        /*[c*/q = xs.Select(v => v + a);/*]c*/ a = 100; Console.WriteLine(q.First());
        /*[d*/q = from v in xs select v + a;/*]d*/ a = 200; Console.WriteLine(q.First());
        Func<int> g = null!;
        /*[e*/g = () => ++a;/*]e*/ g(); Console.WriteLine(a);
        var s = new S();
        /*[f*/g = () => s.x;/*]f*/ s.Inc(); Console.WriteLine(g());
        /*[h*/g = delegate { return a; };/*]h*/ a = 300; Console.WriteLine(g());
        /*[i*/int L() => a; g = L;/*]i*/ a = 400; Console.WriteLine(g());
        /*[j*/IEnumerable<int> It() { yield return a; } q = It();/*]j*/ a = 500; Console.WriteLine(q.First());
        Lazy<int> lz = null!;
        /*[k*/lz = new Lazy<int>(() => a);/*]k*/ a = 600; Console.WriteLine(lz.Value);
        int w = 0;
        /*[l*/g = () => w;/*]l*/ Bump(ref w); Console.WriteLine(g());
        int w2 = 0;
        /*[m*/g = () => w2;/*]m*/ (w2, _) = (7, 8); Console.WriteLine(g());
        int w3 = 0;
        /*[n*/g = () => w3;/*]n*/ int.TryParse("12", out w3); Console.WriteLine(g());
        int w4 = 0;
        /*[o*/g = () => w4;/*]o*/ Console.WriteLine(g());
        int w5 = 0;
        g = /*[p*/new Func<int>(() => w5)/*]p*/; w5 = 3; Console.WriteLine(g());
        int w6 = 0; Func<Func<int>> gg = null!;
        /*[r*/gg = () => () => w6;/*]r*/ w6++; Console.WriteLine(gg()());
        int w7 = 0;
        /*[t*/var qq = from v in xs let k = v + w7 select k; q = qq;/*]t*/ w7 = 1000; Console.WriteLine(q.First());
        var s2 = new S();
        /*[u*/g = () => s2.x;/*]u*/ s2.x = 5; Console.WriteLine(g());
        int w8 = 0; Task<int> tk;
        /*[v*/tk = new Task<int>(() => w8);/*]v*/ w8 = 5; tk.RunSynchronously(); Console.WriteLine(tk.Result);
        int w9 = 0; 
        while (w9 < 2) { /*[x*/fs.Add(() => w9);/*]x*/ w9++; }
        Console.WriteLine(fs[^1]());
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
