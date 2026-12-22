// ATTACK a -
// ATTACK c -
// ATTACK e -
using System.Runtime.CompilerServices;
class P {
    static bool Check(bool c, [CallerArgumentExpression(nameof(c))] string? e = null) { Console.WriteLine(e!.Length + ":" + e.Replace("\r", "R")); return c; }
    static void Main() {
        int a = 1, b = 2;
        /*[a*/Check(a >
                0);
        b++;/*]a*/
        var x = /*[c*/Check(a >
            0) && b > 0/*]c*/;
        /*[e*/Check(a > 0); Check(b >   0);/*]e*/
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
