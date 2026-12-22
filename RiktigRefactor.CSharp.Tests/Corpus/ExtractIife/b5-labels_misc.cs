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
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Main() {
        int i = 0;
        /*[a*/again: i++; if (i < 3) goto again;/*]a*/ Console.WriteLine(i);
        goto L2;
        /*[b*/L2: i++;/*]b*/ Console.WriteLine(i);
        for (int j = 0; j < 3; j++) { /*[c*/if (j == 1) continue; Console.WriteLine(j);/*]c*/ }
        for (int j = 0; j < 3; j++) { /*[d*/for (int k = 0; k < 3; k++) { if (k == 1) break; Console.WriteLine(k); }/*]d*/ }
        /*[e*/switch (i) { case 4: Console.WriteLine("four"); goto case 5; case 5: Console.WriteLine("five"); break; default: goto case 4; }/*]e*/
        /*[f*/while (true) { i++; if (i > 10) break; }/*]f*/ Console.WriteLine(i);
        /*[g*/int Rec(int n) => n <= 1 ? 1 : n * Rec(n - 1); Console.WriteLine(Rec(5));/*]g*/
        /*[h*/Func<int, int> fib = null!; fib = n => n < 2 ? n : fib(n - 1) + fib(n - 2); Console.WriteLine(fib(10));/*]h*/
        /*[i*/try { F(1); throw new Exception("z"); } catch (Exception ex) when (F(2) > 0) { Console.WriteLine(ex.Message); } finally { F(3); }/*]i*/
        /*[j*/lock (typeof(P)) { i++; }/*]j*/ Console.WriteLine(i);
        /*[k*/var en = Iter().GetEnumerator(); en.MoveNext(); Console.WriteLine(en.Current);/*]k*/
        /*[l*/var t = Task.Run(async () => { await Task.Yield(); return 5; }); Console.WriteLine(t.Result);/*]l*/
        /*[m*/unsafe { int z = 5; int* pz = &z; Console.WriteLine(*pz); }/*]m*/
        /*[n*/checked { i += 1; } unchecked { i += int.MaxValue; i -= int.MaxValue; }/*]n*/ Console.WriteLine(i);
        /*[o*/Span<int> sp = stackalloc int[3]; sp[0] = i; Console.WriteLine(sp[0]);/*]o*/
        /*[p*/foreach (var v in new[] { 1, 2 }) { if (v == 2) break; Console.WriteLine(v); }/*]p*/
        /*[q*/IEnumerable<int> It2() { yield return 1; yield break; } Console.WriteLine(It2().Count());/*]q*/
        /*[r*/static int Sq(int v) => v * v; Console.WriteLine(Sq(i));/*]r*/
        /*[s*/using (var ms = new MemoryStream()) { ms.WriteByte(1); Console.WriteLine(ms.Length); }/*]s*/
        /*[t*/do { i--; } while (i > 0);/*]t*/ Console.WriteLine(i);
    }
    static IEnumerable<int> Iter() { yield return 7; }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
