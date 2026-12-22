// ATTACK sel -
// ATTACK s -
// ATTACK c -
class P {
    static int F(int x) { Console.WriteLine("F" + x); return x; }
    static void Main() {
        int price = 3, qty = 4;
        var total = /*[sel*/price * F(qty)/*]sel*/;
        /*[s*/total++; Console.WriteLine(total);/*]s*/
        Console.WriteLine(/*[c*/total/*]c*/);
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
