// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK k -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK w -
class P {
    static event Action? Ev;
    static List<Action> acts = new();
    static void Reg(Action a) => acts.Add(a);
    static void Main() {
        int a = 0;
        /*[a*/Action inc = () => a++; inc(); inc();/*]a*/ Console.WriteLine(a);
        /*[b*/Action inc2 = () => a++; Ev += inc2;/*]b*/ Ev!(); Console.WriteLine(a);
        var fs = new List<Func<int>>(); int c = 0;
        for (int i = 0; i < 3; i++) { /*[c*/fs.Add(() => c); c++;/*]c*/ }
        foreach (var f in fs) Console.Write(f()); Console.WriteLine();
        int d = 0;
        /*[d*/Reg(() => Console.WriteLine(d)); d = 5;/*]d*/ acts[^1]();
        int e = 0;
        /*[e*/Reg(() => Console.WriteLine(e));/*]e*/ acts[^1]();
        int f2 = 0;
        /*[f*/int Sq() => f2 * f2; f2 = 3; Console.WriteLine(Sq());/*]f*/
        int g = 0;
        /*[g*/var lazy = new[] { 1, 2 }.Select(v => v + g); g = 10; Console.WriteLine(lazy.Sum());/*]g*/
        int h = 0;
        for (int i = 0; i < 2; i++) { /*[h*/h++; Reg(() => Console.WriteLine(h));/*]h*/ }
        acts[^1](); acts[^2]();
        int k = 0; 
        /*[k*/Reg(() => k++);/*]k*/ acts[^1](); Console.WriteLine(k);
        int m = 0; Action? keep = null;
        for (int i = 0; i < 2; i++) { /*[m*/keep ??= () => Console.WriteLine(m); m = i + 10;/*]m*/ }
        keep!();
        int n = 0; 
        for (int i = 0; i < 2; i++) { /*[n*/keep = () => Console.WriteLine(n);/*]n*/ }
        n = 9; keep!();
        int o = 0;
        L: /*[o*/Reg(() => Console.WriteLine(o));/*]o*/ if (o++ < 1) goto L;
        acts[^2]();
        int p = 5; int qv;
        /*[p*/Func<int> rd = () => p; qv = rd();/*]p*/ Console.WriteLine(qv); p = 6;
        int r = 1;
        /*[r*/Reg(() => Console.WriteLine(r));/*]r*/ M(out r); acts[^1]();
        int s = 1;
        /*[s*/Reg(() => Console.WriteLine(s));/*]s*/ s += 0; acts[^1]();
        int t = 1;
        do { /*[t*/Reg(() => Console.WriteLine(t));/*]t*/ } while (t++ < 2); acts[^2]();
        int u = 1;
        /*[u*/Reg(() => Console.WriteLine(u));/*]u*/ foreach (var z in new[] { 1 }) (u, _) = (z + 50, 0); acts[^1]();
        int w = 1;
        /*[w*/Reg(() => Console.WriteLine(w));/*]w*/ if (new object() is not int) { ref int rw = ref w; rw = 77; } acts[^1]();
    }
    static void M(out int v) => v = 42;
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
