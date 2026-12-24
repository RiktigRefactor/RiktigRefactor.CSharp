// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c)
    {
        if (c)
        {
            T("1t");
        }
        else
        {
            T("1e");
        }
        /*@a*/T("A"); T("A2");
        if (c)
        {
            T("2t");
        }
        else
        {
            T("2e");
        } /*@b*/T("B");
        if (c) { T("3t"); } else { T("3e"); } /*@c*/T("C"); T("C2");
        { if (c) { T("4t"); } else { T("4e"); } /*@d*/T("D"); }
        if (c) { T("5t"); } else { T("5e"); }
        /*@e*/T("E"); // trailing note
        T("E2");
        if (c) { T("6t"); /* x */ } else { T("6e"); // y
        }
        /*@f*/T("F"); /* trailing */ T("F2");
        if (c) {} else {}
        /*@g*/T("G");
        if (c) { T("8t");
            T("8t2"); } else
        { T("8e"); }
        T("pre"); if (c) { T("9t"); } else { T("9e"); } /*@h*/T("H"); T("H2");
    }
    static void Main() { Run(true); Run(false); }
}
