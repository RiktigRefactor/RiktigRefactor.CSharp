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
class P {
    static void Main() {
        string? ns = null; int x = 2; int? ni = 3;
        var t6 = (/*[a*/ns?.Length/*]a*/, 2); Console.WriteLine(t6);
        var t7 = (/*[b*/x + 1/*]b*/, 2); Console.WriteLine(t7);
        var t8 = /*[c*/ns?.Length/*]c*/; Console.WriteLine(t8);
        var t9 = (2, /*[d*/ni + 1/*]d*/); Console.WriteLine(t9);
        var (p, q) = (/*[e*/x + 1/*]e*/, 2); Console.WriteLine(p + q);
        var t10 = (a: /*[f*/x + 1/*]f*/, b: 2); Console.WriteLine(t10.a);
        var arr = new[] { /*[g*/ns?.Length/*]g*/, 2 }; Console.WriteLine(arr.Length);
        var an = new { A = /*[h*/ns?.Length/*]h*/ }; Console.WriteLine(an);
        var c = true ? /*[i*/ns?.Length/*]i*/ : 5; Console.WriteLine(c);
        var l = new List<int?> { /*[j*/ns?.Length/*]j*/ }; Console.WriteLine(l.Count);
        var t11 = (/*[k*/ns?.Length ?? 0/*]k*/, 2); Console.WriteLine(t11);
        var t12 = (/*[l*/ns == null ? (int?)null : 1/*]l*/, 2); Console.WriteLine(t12);
        (int?, int) t13 = (/*[m*/ns?.Length/*]m*/, 2); Console.WriteLine(t13);
        var t14 = (/*[n*/(int?)x/*]n*/, 2); Console.WriteLine(t14);
        var t15 = (/*[o*/ns?.ToString()/*]o*/, 2); Console.WriteLine(t15);
        var t16 = (/*[p*/x.ToString()/*]p*/, 2); Console.WriteLine(t16);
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
