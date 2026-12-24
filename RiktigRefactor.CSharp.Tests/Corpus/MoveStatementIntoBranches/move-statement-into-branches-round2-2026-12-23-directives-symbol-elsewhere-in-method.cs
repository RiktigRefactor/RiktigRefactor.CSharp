// ATTACK a -
// ATTACK b -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c, bool z)
    {
#if FOO && !BAR
        garbage here (
#endif
        T("start");
        if (z) { T("z"); }
#if FOO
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
    static void Run2(bool c, bool z)
    {
        if (z) { T("z"); }
#if FOO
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
        /*@b*/T("B");
        T("end");
#if FOO
#if !BAR
        garbage here (
#endif
#endif
    }
    static void Main() { Run(true, true); Run(false, true); Run2(true, false); Run2(false, false); }
}
