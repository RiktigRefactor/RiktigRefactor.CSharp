// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System.Runtime.CompilerServices;
class P {
    static bool Check(bool c, [CallerArgumentExpression(nameof(c))] string? e = null) { Console.WriteLine(e!.Length + ":" + e); return c; }
    static void Main() {
        int a = 1, b = 2;
        /*[a*/Check(a >
                0);
        b++;/*]a*/
        /*[b*/if (a > 0) {
            Check(a >
                  0 &&
              b > 0);
        }/*]b*/
        var x = /*[c*/Check(a >
            0) && b > 0/*]c*/;
        /*[d*/a++; Check(a
            > 0);/*]d*/
        /*[e*/Check(a > 0); Check(b >   0);/*]e*/
        /*[f*/Check(
            a > 0
        );/*]f*/
		/*[g*/Check(a	>
			0);/*]g*/
        /*[h*/
        Check(a /* c */ > // d
            0);
        /*]h*/
        Console.WriteLine(a + b);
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
