// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
#if FOO
    static void Run(bool c, bool z)
    {
        if (z) { T("z"); } else
#else
    static void Run(bool c, bool z)
    {
#endif
        {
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
    }
    static Action<bool, bool> Lam = (c, z) =>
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
    };
    static void Run3(bool c, bool z)
    {
        void Local()
        {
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
        if (z) { T("z"); }
#if FOO
        else
#endif
        Local();
    }
    static void Main() { Run(true, true); Run(false, true); Lam(true, false); Lam(false, false); Run3(true, true); Run3(false, false); }
}
