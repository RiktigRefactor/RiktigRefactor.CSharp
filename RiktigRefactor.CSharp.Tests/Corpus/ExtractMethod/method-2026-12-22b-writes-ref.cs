// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
// ATTACK j Extracted
// ATTACK k Extracted
// ATTACK l Extracted
using System;
using System.Threading;
class P
{
    static void Main()
    {
        int x = 1;
        /*[a*/ref int r = ref x; r = 5;/*]a*/
        Console.WriteLine(x);
        int y = 1;
        /*[b*/Interlocked.Increment(ref y);/*]b*/
        Console.WriteLine(y);
        int z = 1;
        /*[c*/int.TryParse("42", out z);/*]c*/
        Console.WriteLine(z);
        int a = 1, b = 2;
        /*[d*/(a, b) = (b, a);/*]d*/
        Console.WriteLine(a + " " + b);
        int? n = null;
        /*[e*/n ??= 5;/*]e*/
        Console.WriteLine(n);
        (int p, int q) t = (1, 2);
        /*[f*/t.p = 9;/*]f*/
        Console.WriteLine(t);
        int w = 1;
        /*[g*/void L() { w++; } L(); L();/*]g*/
        Console.WriteLine(w);
        int u;
        /*[h*/u = 3; Console.WriteLine(u);/*]h*/
        Console.WriteLine(u);
        int v;
        /*[i*/int.TryParse("7", out v);/*]i*/
        Console.WriteLine(v);
        /*[j*/int m; Console.WriteLine("j");/*]j*/
        m = 5; Console.WriteLine(m);
        /*[k*/int.TryParse("8", out var o); Console.WriteLine(o is int g ? g : 0);/*]k*/
        Console.WriteLine(o);
        /*[l*/var (c1, c2) = (1, "s"); int d1 = 1, d2 = 2;/*]l*/
        Console.WriteLine(c1 + c2 + d1 + d2);
    }
}
