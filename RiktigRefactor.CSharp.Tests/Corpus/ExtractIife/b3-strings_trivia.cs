// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
class P {
    static void Main() {
        int a = 1; string s = "", t = "", u = "", w = "";
        /*[a*/s = @"line1
line2
    line3";
        t = "x";/*]a*/
        Console.WriteLine(s + t);
        /*[b*/u = """
            raw1
              raw2
            """;
        t = "y";/*]b*/
        Console.WriteLine(u + t);
        /*[c*/w = $@"i{a}
  j{a +
1}
k";
        t = "z";/*]c*/
        Console.WriteLine(w + t);
        /*[d*/s = $"""
    A{a}
      B
    """; t = "q";/*]d*/
        Console.WriteLine(s + t);
        var e = /*[e*/@"m1
m2" + a/*]e*/;
        Console.WriteLine(e);
            /*[f*/if (a > 0) {
                s = @"deep
  er";
            }/*]f*/
        Console.WriteLine(s);
        /*[g*/s = "a" + // comment
            "b"; /* c1 */ t = "c"; // trailing/*]g*/
        Console.WriteLine(s + t);
		/*[h*/s = @"tab
	tabbed";
		t = "h";/*]h*/
        Console.WriteLine(s + t);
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
