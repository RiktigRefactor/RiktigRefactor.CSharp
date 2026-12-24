// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
#if FOO && !BAR
#error FOO needs BAR
#endif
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
    }
    static void Run2(bool c, bool z)
    {
        if (z) { T("z"); }
#if FOO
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
#if FOO && !BAR
    static void Broken( { }
#endif
#if FOO
#if BAR
    static void Run3(bool c, bool z)
    {
        if (z) { T("z"); }
        else
#else
    static void Run3(bool c, bool z
    {
#endif
#else
    static void Run3(bool c, bool z)
    {
#endif
        if (c)
        {
            T("3t");
        }
        else
        {
            T("3e");
        }
        /*@c*/T("C");
    }
    static void Main() { Run(true, true); Run(false, true); Run(true, false); Run(false, false); Run2(true, true); Run2(false, false); Run3(true, true); Run3(false, true); }
}
