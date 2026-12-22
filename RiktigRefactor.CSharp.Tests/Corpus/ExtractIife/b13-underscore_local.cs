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
    static int F(out int a) { a = 1; return 2; }
    static void Main() {
        int _ = 5, y = 1;
        /*[a*/_++;/*]a*/ Console.WriteLine(_);
        var r = /*[b*/_ + y/*]b*/; Console.WriteLine(r);
        /*[c*/_ += y; y += _;/*]c*/ Console.WriteLine(_ + " " + y);
        /*[d*/_ = F(out y);/*]d*/ Console.WriteLine(_ + " " + y);
        /*[e*/F(out _);/*]e*/ Console.WriteLine(_ + " " + y);
        /*[f*/(_, y) = (10, 20);/*]f*/ Console.WriteLine(_ + " " + y);
        var r2 = /*[g*/new[] { 1, 2 }.Select(_ => _ + 1).Sum() + _/*]g*/; Console.WriteLine(r2);
    }
}
class Q {
    static int G(out int a) { a = 1; return 2; }
    public static void Run() {
        int y = 0, z = 0;
        /*[h*/_ = G(out y); (_, z) = (3, 4); G(out _);/*]h*/ Console.WriteLine(y + z);
        var r = /*[i*/new[] { 1 }.Select((_, _) => y).Sum()/*]i*/;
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
