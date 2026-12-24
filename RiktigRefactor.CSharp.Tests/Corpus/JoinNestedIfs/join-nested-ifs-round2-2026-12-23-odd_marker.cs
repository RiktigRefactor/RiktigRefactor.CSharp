// ATTACK inner -
// ATTACK atif -
// ATTACK instr -
// ATTACK incomment -
// ATTACK indisabled -
// ATTACK single -
// ATTACK blockonly -
// ATTACK three -
// ATTACK three2 -
// ATTACK iflike -
// ATTACK twoifs -
// ATTACK whilebody -
// ATTACK ifelseif -
// ATTACK ternary -
// ATTACK sw -
// ATTACK declonly -
using System;
class P
{
    static void W(object? o) { Console.WriteLine(o); }
    static void Main()
    {
        bool p = true, q = true; int @if = 1;
        if (p)
        {
            /*@inner*/if (q)
            {
                W("x");
            }
        }
        /*@atif*/@if = 2; W(@if);
        string s = "/*@instr*/if (p) { if (q) { } }"; W(s.Length);
        // /*@incomment*/if (p) { if (q) { } }
#if false
        /*@indisabled*/if (p) { if (q) { } }
#endif
        /*@single*/if (p) W("single");
        /*@blockonly*/if (p) { W("block"); }
        /*@three*/if (p) { if (q) { if (p) { W("three"); } } }
        if (p) { /*@three2*/if (q) { if (p) { W("three2"); } } }
        /*@iflike*/if (p) { if (q) W("a"); else W("b"); }
        /*@twoifs*/if (p) { if (q) W("a"); if (q) W("b"); }
        /*@whilebody*/if (p) { while (q) { W("w"); break; } }
        /*@ifelseif*/if (p) { if (q) W("a"); else if (p) W("b"); }
        /*@ternary*/if (p) { _ = q ? 1 : 2; }
        /*@sw*/if (p) { switch (q) { case true: W("sw"); break; } }
        /*@declonly*/if (p) { if (q) { } W("after"); }
    }
}
