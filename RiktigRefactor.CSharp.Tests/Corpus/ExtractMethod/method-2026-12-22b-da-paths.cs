// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
struct S { public int a, b; }
class P
{
    static void Main(string[] args)
    {
        bool c = args.Length == 0;
        int z;
        /*[a*/if (c) z = 1;/*]a*/
        z = 2; Console.WriteLine(z);
        int y;
        /*[b*/if (c) y = 1; else throw new Exception();/*]b*/
        Console.WriteLine(y);
        S s;
        /*[c*/s.a = 1;/*]c*/
        s.b = 2; Console.WriteLine(s.a + s.b);
        int w;
        /*[d*/bool ok = c; if (ok) w = 1;/*]d*/
        if (ok) { w = 2; Console.WriteLine(w); }
        int q;
        if (c) { /*[e*/q = 1;/*]e*/ } else { q = 2; }
        Console.WriteLine(q);
        int r;
        /*[f*/while (true) { r = 1; break; }/*]f*/
        Console.WriteLine(r);
        object ob = 5;
        /*[g*/if (!(ob is int k)) throw new Exception();/*]g*/
        Console.WriteLine(k);
    }
}
