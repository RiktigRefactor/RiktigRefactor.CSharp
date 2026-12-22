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
class Foo {
    int field1 = 3;
    void M<Foo>(Foo z) { var r = /*[a*/field1 + 1/*]a*/; Console.WriteLine(r); }
    void N() { int @this = 5; var r = /*[b*/field1 + @this/*]b*/; Console.WriteLine(r); }
    void O() { int @class = 5, @int = 6, var = 7, async = 8, await = 9, dynamic = 10, record = 11, nameof = 12, scoped = 13, _ = 14, value = 15, global = 16, @event = 17;
        var r = /*[c*/@class + @int + var + async + await + dynamic + record + nameof + scoped + _ + value + global + @event/*]c*/; Console.WriteLine(r);
        /*[d*/@class++; var++; _++; scoped++; await++;/*]d*/ Console.WriteLine(@class + var + _ + scoped + await);
        int \u0061bc = 1; var r2 = /*[e*/abc + 1/*]e*/; Console.WriteLine(r2);
        int caf\u00e9 = 2; var r3 = /*[f*/café + 1/*]f*/; Console.WriteLine(r3);
        string ast = "𝒳𝒳"; int xx = 3; var yy = ast + /*[g*/xx * 1/*]g*/; Console.WriteLine(yy); var zz = "𝒳𝒳𝒳" + /*[h*/(xx * 2).ToString()/*]h*/; Console.WriteLine(zz);
        int self = 1, me = 2, _this = 3, this_ = 4, @params = 5; var r4 = /*[i*/field1 + self + me + _this + this_ + @params/*]i*/; Console.WriteLine(r4);
    }
    static void Main() { var f = new global::Foo(); f.M<int>(1); f.N(); f.O(); Sh.Run(); Sh2.Run(); }
}
class Func<A, B> { }
class Action { }
static class Sh {
    public static void Run() { int a = 1; var r = /*[j*/a + 1/*]j*/; Console.WriteLine(r); /*[k*/Console.WriteLine(a);/*]k*/ /*[l*/a++;/*]l*/ Console.WriteLine(a); }
}
namespace N1 { class System { } class Sh3 { public static int Run() { int a = 1; return /*[m*/a + 1/*]m*/; } } }
static class Sh2 {
    class List<T> { public int Count => 42; }
    class String { }
    public static void Run() {
        var l = new List<int>(); var r = /*[n*/l.Count + 1/*]n*/; Console.WriteLine(r);
        var gl = new global::System.Collections.Generic.List<int>(); var r2 = /*[o*/gl.Count + 1/*]o*/; Console.WriteLine(r2);
        string s = "abc"; var r3 = /*[p*/s.Length/*]p*/; Console.WriteLine(r3);
        Console.WriteLine(N1.Sh3.Run());
        var tup = (alpha: 1, beta: "b"); var r4 = /*[q*/tup.alpha + tup.beta/*]q*/; Console.WriteLine(r4);
        (int, int)? nt = (1, 2); var r5 = /*[r*/nt!.Value.Item1/*]r*/; Console.WriteLine(r5);
        int? ni = 3; var r6 = /*[s*/ni + 1/*]s*/; Console.WriteLine(r6);
        int[][,] jag = new int[1][,]; var r7 = /*[t*/jag.Length/*]t*/; Console.WriteLine(r7);
        nint nn = 5; var r8 = /*[u*/nn + 1/*]u*/; Console.WriteLine(r8.GetType());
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
