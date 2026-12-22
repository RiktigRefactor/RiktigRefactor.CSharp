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
// ATTACK u -
delegate int RefD(ref int x);
unsafe class P {
    static void Main() {
        var f1 = (int x = 5) => x; var r1 = /*[a*/f1() + 1/*]a*/; Console.WriteLine(r1);
        var f2 = (params int[] xs) => xs.Length; var r2 = /*[b*/f2(1, 2, 3)/*]b*/; Console.WriteLine(r2);
        var f3 = (ref int x) => x++; int n = 1; var r3 = /*[c*/f3.GetType().Name.Length > 0/*]c*/; Console.WriteLine(r3);
        var f4 = (int x) => x; var r4 = /*[d*/f4(2)/*]d*/; Console.WriteLine(r4);
        delegate*<int, int> fp = &Id; var r5 = /*[e*/fp(3)/*]e*/; Console.WriteLine(r5);
        int*[] pa = new int*[2]; var r6 = /*[f*/pa.Length/*]f*/; Console.WriteLine(r6);
        var big = (1, 2, 3, 4, 5, 6, 7, 8, 9); var r7 = /*[g*/big.Item9 + big.Item1/*]g*/; Console.WriteLine(r7);
        int q1 = 1, q2 = 2, q3 = 3, q4 = 4, q5 = 5, q6 = 6, q7 = 7, q8 = 8, q9 = 9;
        /*[h*/q1++; q2++; q3++; q4++; q5++; q6++; q7++; q8++; q9++;/*]h*/ Console.WriteLine(q1 + q2 + q3 + q4 + q5 + q6 + q7 + q8 + q9);
        dynamic dy = 1; int w = 0;
        /*[i*/dy = dy + 1; w++;/*]i*/ Console.WriteLine(dy + w);
        /*[j*/dy++;/*]j*/ Console.WriteLine(dy);
        object ob = 1; string? ns = null; int? ni = null;
        /*[k*/ob = "s"; ns = "t"; ni = 5;/*]k*/ Console.WriteLine(ob + ns + ni);
        var loc = new Loc1(); var r8 = /*[l*/loc.V + 1/*]l*/; Console.WriteLine(r8);
        var gen = new Outer<int>.Inner<string>(); var r9 = /*[m*/gen.ToString()!.Length > 0/*]m*/; Console.WriteLine(r9);
        var arr = new[] { new { A = 1 } }; var r10 = /*[n*/arr.Length/*]n*/; Console.WriteLine(r10);
        var lst = new List<(int a, string b)> { (1, "x") }; var r11 = /*[o*/lst[0].a + lst[0].b/*]o*/; Console.WriteLine(r11);
        Gen<int>(5); Gen<string>("s");
    }
    static int Id(int v) => v;
    static void Gen<T>(T t) { T? d = default; var r = /*[p*/EqualityComparer<T>.Default.Equals(t, d)/*]p*/; Console.WriteLine(r);
        var r2 = /*[q*/t is int i ? i : -1/*]q*/; Console.WriteLine(r2); var r3 = /*[r*/typeof(T).Name + (t is null)/*]r*/; Console.WriteLine(r3);
        /*[s*/d = t;/*]s*/ Console.WriteLine(d);
        var r4 = /*[t*/default(T) is null/*]t*/; Console.WriteLine(r4); var r5 = /*[u*/new List<T> { t }.Count/*]u*/; Console.WriteLine(r5); }
    class Loc1 { public int V = 1; }
}
class Outer<A> { public class Inner<B> { } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
