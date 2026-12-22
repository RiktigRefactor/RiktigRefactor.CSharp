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
// ATTACK t -
class P {
    static bool M(out int a, out string b) { a = 1; b = "b"; return true; }
    static (int a, string b) T() => (5, "t");
    static void Main() {
        object o = 42;
        /*[a*/var ok = o is var k2;/*]a*/ Console.WriteLine(k2);
        /*[b*/M(out var q1, out _);/*]b*/ Console.WriteLine(q1);
        /*[c*/(var d1, int d2) = (1, 2);/*]c*/ Console.WriteLine(d1 + d2);
        /*[d*/_ = M(out int z1, out var z2);/*]d*/ Console.WriteLine(z1 + z2);
        /*[e*/var tt = T();/*]e*/ Console.WriteLine(tt.a + tt.b);
        /*[f*/var fn = () => 1;/*]f*/ Console.WriteLine(fn());
        /*[g*/dynamic dy = 1;/*]g*/ Console.WriteLine(dy + 1);
        /*[h*/int a1 = 1, a2 = a1 + 1;/*]h*/ Console.WriteLine(a1 + a2);
        /*[i*/var nul = (string?)null; var arr = new[] { 1, 2 };/*]i*/ Console.WriteLine(nul + arr.Length);
        /*[j*/var b1 = o is int k3 && k3 > 0;/*]j*/ if (b1) Console.WriteLine(b1);
        /*[k*/if (o is not int k4) throw new Exception();/*]k*/ Console.WriteLine(k4);
        /*[l*/var (u1, (u2, u3)) = (1, (2, "x"));/*]l*/ Console.WriteLine(u1 + u2 + u3);
        /*[m*/long L1 = 5; object ob1 = "s"; IEnumerable<int> ie = new List<int>(); int? ni = 3;/*]m*/ Console.WriteLine(L1.GetType() + " " + ob1 + ie.Count() + ni);
        /*[n*/var named = (x: 1, y: 2);/*]n*/ Console.WriteLine(named.x + named.y);
        /*[o*/Func<int, int> sq = v => v * v;/*]o*/ Console.WriteLine(sq(3));
        /*[p*/var an = new { A = 1 };/*]p*/ Console.WriteLine(an.A);
        /*[q*/int w1; w1 = 5; int w2;/*]q*/ w2 = w1; Console.WriteLine(w2);
        /*[r*/int e1 = 1;/*]r*/ e1++; { int e2 = e1; Console.WriteLine(e2); }
        /*[s*/while (!M(out var lp, out _)) { }/*]s*/
        /*[t*/var s1 = o switch { int n1 => n1, _ => 0 };/*]t*/ Console.WriteLine(s1);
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
