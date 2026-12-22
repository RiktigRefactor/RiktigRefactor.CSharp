// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
class P {
    public int x;
    int Twice() => x * 2;
    int A(P other) => /*[a*/new[] { other }.Select(@this => @this.x + x).Sum()/*]a*/;
    int B(P other) { int r; /*[b*/Func<P, int> f = @this => @this.x * 100 + x; r = f(other);/*]b*/ return r; }
    int C(P other) { int r; /*[c*/int L(P @this) => @this.x * 100 + Twice(); r = L(other);/*]c*/ return r; }
    int D(P other) => /*[d*/new[] { other }.Select(q => { var @this = q; return @this.x * 100 + x; }).Sum()/*]d*/;
    int E(P other) { int r = 0; /*[e*/foreach (var @this in new[] { other }) r += @this.x * 100 + x;/*]e*/ return r; }
    int F(object o) => /*[f*/new[] { o }.Select(z => z is P @this ? @this.x * 100 + x : 0).Sum()/*]f*/;
    int G(P other) => /*[g*/new[] { other }.Sum(static @this => @this.x) + x/*]g*/;
    int H(P other) => /*[h*/(from @this in new[] { other } select @this.x * 100 + x).Sum()/*]h*/;
    int I(P other) { int r; /*[i*/Func<P, Func<int>> f = @this => () => @this.x * 100 + this.x; r = f(other)();/*]i*/ return r; }
    static void Main() { var p = new P { x = 1 }; var o = new P { x = 7 };
        Console.WriteLine(p.A(o) + " " + p.B(o) + " " + p.C(o) + " " + p.D(o) + " " + p.E(o) + " " + p.F(o) + " " + p.G(o) + " " + p.H(o) + " " + p.I(o)); }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
