// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c, bool z)
    {
        int k = 2;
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
#if FOO
        while (k-- > 0)
#endif
        // comment

        if (c)
        {
            T("2t");
        }
        else
        {
            T("2e");
        }
        /*@b*/T("B");
#if !FOO
#else
        if (z)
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
#if FOO && BAR
        lock (typeof(P))
#elif BAR
        using (null)
#elif BAZ || QUX
        for (int i = 0; i < 2; i++)
#endif
        if (c)
        {
            T("4t");
        }
        else
        {
            T("4e");
        }
        /*@d*/T("D");
        T("mid");
#if FOO
        if (z) T("zz"); else
#endif
        /* c */ if (c)
        {
            T("5t");
        }
        else
        {
            T("5e");
        }
        /*@e*/T("E");
#if FOO
        foreach (var q in new[] { 1, 2 })
#pragma warning disable CS0162
#endif
        if (c)
        {
            T("6t");
        }
        else
        {
            T("6e");
        }
        /*@f*/T("F");
#if FOO
        if (z)
#endif
        {
            T("pre");
        }
#if FOO
        else
#endif
        if (c)
        {
            T("7t");
        }
        else
        {
            T("7e");
        }
        /*@g*/T("G");
#if FOO
        if (z) { } else
#if BAR
        {
#endif
#endif
        if (c)
        {
            T("8t");
        }
        else
        {
            T("8e");
        }
        /*@h*/T("H");
        if (c)
        {
            T("9t");
        }
        else
        {
            T("9e");
        }
        /*@i*/T("I");
#if FOO
        T("after");
#endif
        T("x");
#if DEBUG
        T("debug-pre");
#endif
        if (c)
        {
            T("10t");
        }
        else
        {
            T("10e");
        }
        /*@j*/T("J");
        if (z) T("z2");
#if FOO
        else
#endif

        if (c)
        {
            T("11t");
        }
        else
        {
            T("11e");
        }
        /*@k*/T("K");
        #if FOO
        do {
        #endif
        if (c)
        {
            T("12t");
        }
        else
        {
            T("12e");
        }
        /*@l*/T("L");
        #if FOO
        } while (k-- > 0);
        #endif
    }
    static void Main() { Run(true, true); Run(false, true); Run(true, false); Run(false, false); }
}
