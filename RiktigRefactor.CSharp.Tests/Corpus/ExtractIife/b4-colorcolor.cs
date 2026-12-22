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
class Color { public static Color Red = new(); public int Val = 7; public static int Stat() => 1; public int Inst() => 2; }
class B { protected int prot = 5; protected static int sprot = 6; protected virtual int V() => 1; }
class P : B {
    Color Color = new();
    int x = 3; static int sx = 4;
    protected override int V() => 2;
    int this[int i] => i * 2;
    void Run() {
        var a = /*[a*/Color.Stat() + Color.Inst()/*]a*/; Console.WriteLine(a);
        var b = /*[b*/Color.Red.Val + Color.Val/*]b*/; Console.WriteLine(b);
        var c = /*[c*/prot + sprot + x + sx + this[2] + V()/*]c*/; Console.WriteLine(c);
        var d = /*[d*/nameof(x) + nameof(this.x) + nameof(Color) + nameof(Color.Val)/*]d*/; Console.WriteLine(d);
        var e = /*[e*/ReferenceEquals(this, this) && this is B && GetType() == typeof(P)/*]e*/; Console.WriteLine(e);
        var f = /*[f*/new[] { 1, 2 }.Select(Twice).Sum()/*]f*/; Console.WriteLine(f);
        var g = /*[g*/new[] { 1, 2 }.Select(v => v + x).Sum()/*]g*/; Console.WriteLine(g);
        /*[h*/x++; this.x++; sx++; prot++;/*]h*/ Console.WriteLine(x + sx + prot);
        var h = /*[i*/ToString()!.Length + GetHashCode() * 0 + (Equals(this) ? 1 : 0)/*]i*/; Console.WriteLine(h);
        var i = /*[j*/MemberwiseClone() != null/*]j*/; Console.WriteLine(i);
        var j = /*[k*/new { x, this.Color.Val }.ToString()/*]k*/; Console.WriteLine(j);
        var k = /*[l*/(x, Color.Val).ToString()/*]l*/; Console.WriteLine(k);
        var l = /*[m*/new Inner { y = x }.y/*]m*/; Console.WriteLine(l);
        var m = /*[n*/x is 5 ? x : sx/*]n*/; Console.WriteLine(m);
        var n = /*[o*/this is { x: 5, Color.Val: 7 }/*]o*/; Console.WriteLine(n);
        var o = /*[p*/x switch { 5 => "five", _ => "other" }/*]p*/; Console.WriteLine(o);
        var p2 = /*[q*/$"{x} {x:D3} {Color.Val,4}"/*]q*/; Console.WriteLine(p2);
    }
    int Twice(int v) => v * 2;
    class Inner { public int y; }
    static void Main() => new P().Run();
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
