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
class P {
    static void Main() {
        int a = 1, b = 2, c = 3; string x = "x"; double d = 1e16;
        Console.WriteLine(x + /*[a*/a + b/*]a*/);
        Console.WriteLine(/*[b*/a + b/*]b*/ * c);
        Console.WriteLine(d + /*[c*/1.0 + 1.0/*]c*/);
        Console.WriteLine(a - /*[d*/b - c/*]d*/);
        Console.WriteLine(a /*[e*/+ b/*]e*/);
        Console.WriteLine(/*[f*/ a + b /*]f*/);
        Console.WriteLine((/*[g*/a + b/*]g*/));
        Console.WriteLine(/*[h*/(a + b)/*]h*/);
        Console.WriteLine(/*[i*/a + b)/*]i*/;
        Console.WriteLine(-/*[j*/a * b/*]j*/);
        Console.WriteLine(x?./*[k*/Length.ToString()/*]k*/);
        Console.WriteLine(/*[l*/x?.Length/*]l*/.ToString());
        Console.WriteLine(x./*[m*/Substring(0)/*]m*/);
        Console.WriteLine(/*[n*/x.Substring/*]n*/(0));
        Console.WriteLine(/*[o*/Console/*]o*/.Out != null);
        Console.WriteLine(/*[p*/System.Math/*]p*/.Abs(-1));
        Console.WriteLine(nameof(/*[q*/x.Length/*]q*/));
        Console.WriteLine(/*[r*/a +/*]r*/ b);
        Console.WriteLine(/*[s*/x + a/*]s*/ + b);
        Console.WriteLine(a < b == /*[t*/b < c/*]t*/);
        Console.WriteLine(a /*[u*/< b == b </*]u*/ c);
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
