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
using System.Linq.Expressions;
class P {
    static int F(int v) => v;
    static void Main() {
        Expression<Func<int, int>> e = a => /*[a*/a + 1/*]a*/; Console.WriteLine(e);
        Expression<Func<int, int>> e2 = a => /*[b*/F(a)/*]b*/ + 1; Console.WriteLine(e2);
        var q = new[] { 1, 2, 3 }.AsQueryable();
        var q2 = from v in q where /*[c*/v > 1/*]c*/ select v; Console.WriteLine(q2.Expression);
        var q3 = q.Where(v => /*[d*/v > 2/*]d*/); Console.WriteLine(q3.Expression);
        int k = 5;
        Expression<Func<int>> e3 = () => /*[e*/k * 2/*]e*/; Console.WriteLine(e3.Body.NodeType);
        Expression<Func<int>> e4 = /*[f*/() => k/*]f*/;
        var e5 = /*[g*/Expression.Constant(k)/*]g*/; Console.WriteLine(e5);
        Expression<Func<int, int>> e6 = a => a + /*[h*/2 * 3/*]h*/; Console.WriteLine(e6);
        var q4 = from v in new[] { 1, 2 } where /*[i*/v > 1/*]i*/ select v; Console.WriteLine(q4.Count());
        var q5 = from v in new[] { 1, 2 } let z = /*[j*/v * k/*]j*/ orderby z select /*[k*/z + v/*]k*/; Console.WriteLine(q5.Sum());
        var q6 = from v in /*[l*/new[] { 1, 2 }/*]l*/ from w in /*[m*/new[] { v, k }/*]m*/ select w; Console.WriteLine(q6.Sum());
        var q7 = from v in new[] { 1, 2 } join w in new[] { 1 } on /*[n*/v/*]n*/ equals /*[o*/w + 0/*]o*/ select v; Console.WriteLine(q7.Sum());
        var q8 = from v in new[] { 1, 2 } group v by /*[p*/v % 2/*]p*/ into g select /*[q*/g.Key/*]q*/; Console.WriteLine(q8.Sum());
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
