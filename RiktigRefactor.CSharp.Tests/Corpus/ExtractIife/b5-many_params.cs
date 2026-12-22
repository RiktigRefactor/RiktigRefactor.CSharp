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
    static void Main() {
        int a1 = 1, a2 = 2, a3 = 3, a4 = 4, a5 = 5, a6 = 6, a7 = 7, a8 = 8, a9 = 9, a10 = 10, a11 = 11, a12 = 12, a13 = 13, a14 = 14, a15 = 15, a16 = 16, a17 = 17, a18 = 18;
        var r = /*[a*/a1 + a2 + a3 + a4 + a5 + a6 + a7 + a8 + a9 + a10 + a11 + a12 + a13 + a14 + a15 + a16 + a17/*]a*/; Console.WriteLine(r);
        var r2 = /*[b*/a1 + a2 + a3 + a4 + a5 + a6 + a7 + a8 + a9 + a10 + a11 + a12 + a13 + a14 + a15 + a16/*]b*/; Console.WriteLine(r2);
        /*[c*/Console.WriteLine(a1 + a2 + a3 + a4 + a5 + a6 + a7 + a8 + a9 + a10 + a11 + a12 + a13 + a14 + a15 + a16 + a17);/*]c*/
        /*[d*/Console.WriteLine(a1 + a2 + a3 + a4 + a5 + a6 + a7 + a8 + a9 + a10 + a11 + a12 + a13 + a14 + a15 + a16);/*]d*/
        /*[e*/a1++; a2++; a3++; a4++; a5++; a6++; a7++; a8++; a9++; a10++; a11++; a12++; a13++; a14++; a15++; a16++; a17++; a18++;/*]e*/
        Console.WriteLine(a1 + a18);
        /*[f*/var s = 0; s += a1; Console.WriteLine(s);/*]f*/
        /*[g*/;/*]g*/
        /*[h*/{ }/*]h*/
        /*[i*/{ a1++; }/*]i*/
        Console.WriteLine(a1);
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
