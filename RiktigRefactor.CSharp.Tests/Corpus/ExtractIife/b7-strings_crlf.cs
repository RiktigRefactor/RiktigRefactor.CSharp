// ATTACK a -
// ATTACK b -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
class P {
    static void Main() {
        int a = 1; string s = "", t = "", u = "";
        /*[a*/s = @"line1
line2
    line3";
        t = "x";/*]a*/
        Console.WriteLine(s.Length + t);
        /*[b*/u = """
            raw1
              raw2
            """;
        t = "y";/*]b*/
        Console.WriteLine(u.Length + t);
        var e = /*[e*/@"m1
m2" + a/*]e*/;
        Console.WriteLine(e.Length);
        /*[f*/if (a > 0) {
            s = @"deep
  er";
        }/*]f*/
        Console.WriteLine(s.Length);
        /*[g*/s = $@"i{a}
k"; a++;/*]g*/
        Console.WriteLine(s.Length + a);
        var r = /*[h*/a +
            a/*]h*/;
        Console.WriteLine(r);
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
