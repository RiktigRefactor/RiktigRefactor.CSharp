#undef FOO
// ATTACK a -
// ATTACK b -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c, bool z)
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
        /*@a*/T("A");
        if (z) { T("z"); }
#if false
        else
#endif
        if (c)
        {
            T("2t");
        }
        else
        {
            T("2e");
        }
        /*@b*/T("B");
    }
    static void Main() { Run(true, true); Run(false, true); Run(true, false); Run(false, false); }
}
