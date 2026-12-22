// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
#define FOO
class P {
    static int F(int v) => v;
    static void Main() {
        int a = 1, b = 2;
        /*[a*/a++;
#if FOO
        b++;
#else
        b--;
#endif
        a += b;/*]a*/
        Console.WriteLine(a + b);
        /*[b*/a++;
#pragma warning disable CS0168
        b++;
#pragma warning restore CS0168
        /*]b*/
        Console.WriteLine(a + b);
        /*[c*/a++;
        #region r
        b++;
        #endregion
        a--;/*]c*/
        Console.WriteLine(a + b);
        var x = /*[d*/F(a) +
#if FOO
            F(b)
#else
            F(0)
#endif
            /*]d*/;
        Console.WriteLine(x);
        /*[e*/a++;
#nullable disable
        string s = null;
#nullable restore
        b += s?.Length ?? 1;/*]e*/
        Console.WriteLine(a + b);
#if FOO
        /*[f*/a += 100;/*]f*/
#endif
        Console.WriteLine(a);
#if !FOO
        /*[g*/a += 1000;/*]g*/
#endif
        /*[h*/a++;
#line 500 "other.cs"
        b += Line();
#line default
        a++;/*]h*/
        Console.WriteLine(a + b);
        var y = /*[i*/F(a) + // c1
            /* c2 */ F(b)/*]i*/;
        Console.WriteLine(y);
    }
    static int Line([System.Runtime.CompilerServices.CallerFilePath] string? f = null) => f!.EndsWith("other.cs") ? 1 : 2;
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
