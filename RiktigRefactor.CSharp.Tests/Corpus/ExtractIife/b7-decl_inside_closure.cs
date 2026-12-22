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
class P {
    static List<Action> acts = new();
    static void Reg(Action a) => acts.Add(a);
    static void Main() {
        /*[a*/int y = 5; Reg(() => y++);/*]a*/ acts[^1](); Console.WriteLine(y);
        /*[b*/int z = 5; Reg(() => Console.WriteLine(z));/*]b*/ z = 6; acts[^1]();
        /*[c*/int w = 5; Reg(() => Console.WriteLine(w));/*]c*/ acts[^1](); Console.WriteLine(w);
        /*[d*/int v = 5; int Lf() => v;/*]d*/ v = 9; Console.WriteLine(Lf());
        /*[e*/var list = new List<int> { 1 }; var en = list.Select(q => q + list.Count);/*]e*/ list.Add(2); Console.WriteLine(en.Sum());
        /*[f*/int u = 1; Func<int> gu = () => u;/*]f*/ u = 2; Console.WriteLine(gu());
        /*[g*/int k = 1; Func<int> gk = () => k; k = 2;/*]g*/ Console.WriteLine(gk() + k);
        /*[h*/var (m, n) = (1, 2); Func<int> gm = () => m + n;/*]h*/ n = 5; Console.WriteLine(gm());
        for (int i = 0; i < 2; i++) { /*[i*/int loc = i; Reg(() => Console.WriteLine(loc));/*]i*/ loc += 10; }
        acts[^1](); acts[^2]();
        /*[j*/if (int.TryParse("4", out var pv)) Reg(() => Console.WriteLine(pv));/*]j*/ pv = 44; acts[^1]();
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
