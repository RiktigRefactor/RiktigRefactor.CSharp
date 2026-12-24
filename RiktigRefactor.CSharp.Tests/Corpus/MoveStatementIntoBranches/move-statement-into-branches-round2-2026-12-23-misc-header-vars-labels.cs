// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
class P
{
    static int n = 50;
    static void T(object s) => Console.WriteLine(s);
    static bool Get(out int v) { v = 7; return false; }
    static void A(bool c)
    {
        if (c)
        {
            T("t");
        }
        else if (Get(out var n) | n > 100)
        {
            T("never");
        }
        else
        {
            T("e" + n);
        }
        /*@a*/n++;
        T(P.n);
    }
    static void B(bool c)
    {
        int tries = 0;
    retry:
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@b*/if (++tries < 2) goto retry;
        T(tries);
    }
    static void C(bool c, int k)
    {
        switch (k)
        {
            case 1:
                if (c)
                {
                    T("t"); break;
                }
                else
                {
                    T("e"); goto case 2;
                }
            case 2:
                /*@c*/T("S2");
                break;
            default:
            L: if (c)
                {
                    T("dt");
                }
                else
                {
                    T("de");
                }
                /*@d*/T("SD");
                if (k++ < 4) goto L;
                break;
        }
    }
    static void E(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        {
            /*@e*/T("in block");
        }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        void Loc() { }
        /*@f*/T("after local function");
        Loc();
    }
    static void Main() { foreach (var c in new[] { true, false }) { A(c); B(c); C(c, 1); C(c, 3); E(c); } }
}
