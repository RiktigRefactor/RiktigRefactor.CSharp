// ATTACK a -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c, bool z)
    {
        if (z) { T("z"); }
#if A1 && A2 && A3 && A4 && A5 && A6 && A7 && A8 && A9 && A10 && A11 && A12 && A13 && A14 && A15 && A16 && A17 && A18
        else
#endif
        if (c)
        {
            T("1t");
        }
        else
        {
            T("1e");
        }
        /*@a*/T("A");
    }
    static void Main() { Run(true, true); Run(false, true); Run(true, false); Run(false, false); }
}
