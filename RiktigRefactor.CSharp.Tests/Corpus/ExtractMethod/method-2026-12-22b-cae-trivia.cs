// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
using System.Runtime.CompilerServices;
static class X { public static int Chk(this int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); return v; } }
class P
{
    int f = 1; string? nul = null;
    static bool Check(bool b, [CallerArgumentExpression("b")] string s = "") { Console.WriteLine("[" + s + "]"); return b; }
    void M()
    {
        int x = 1;
        /*[a*/Check(x >
                  0); f++;/*]a*/
        /*[b*/Check(x   >   0 /* c */ ); x++;/*]b*/
        Console.WriteLine(x);
        try { /*[c*/ArgumentNullException.ThrowIfNull(nul);/*]c*/ } catch (ArgumentNullException e) { Console.WriteLine(e.ParamName); }
        /*[d*/f.Chk();/*]d*/
        if (x > 0)
        {
                    /*[e*/Check(x
            > 0);
    Check(
x < 0);/*]e*/
        }
        Console.WriteLine(/*[f*/x.Chk() + f/*]f*/);
        /*[g*/var t = x; t.Chk(); t++;
        Check(t ==
                  3);/*]g*/
        Console.WriteLine(t);
    }
    static void Main() { new P().M(); }
}
