// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Collections.Generic;
class P
{
    const bool Yes = true;
    static void T(string s) => Console.WriteLine(s);
    static void A(bool c)
    {
        if (true)
        {
            T("t");
        }
        else
        {
            return;
        }
        /*@a*/T("A");
    }
    static void B(bool c)
    {
        if (false)
        {
            return;
        }
        else
        {
            T("e");
        }
        /*@b*/T("B");
    }
    static void C(bool c)
    {
        if (c)
        {
            if (Yes) { return; }
        }
        else if (!Yes)
        {
            T("never");
        }
        else
        {
            while (Yes) { if (c) { } else break; }
        }
        /*@c*/T("C");
    }
    static void D(bool c)
    {
        if (c)
        {
            if (Yes || c) { return; }
        }
        else
        {
            if (c && false) { } else { return; }
        }
        /*@d*/T("D");
    }
    static void E(bool c)
    {
        var acts = new List<Action>();
        for (int i = 0; i < 3; i++)
        {
            if (true)
            {
                T("t");
            }
            else
            {
                T("never");
            }
            /*@e*/acts.Add(() => T("lam"));
        }
        T((acts[0] == acts[1]).ToString());
    }
    static void F(bool c)
    {
        var acts = new List<Action>();
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0)
            {
                T("t");
            }
            else
            {
                switch (i) { case 1: continue; default: break; }
            }
            /*@f*/acts.Add(() => T("lam"));
        }
        T((acts.Count > 1 && acts[0] == acts[1]).ToString() + acts.Count);
    }
    static void G(bool c)
    {
        var acts = new List<Action>();
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0)
            {
                T("t");
            }
            else
            {
                while (true) { if (i % 2 == 1) break; }
            }
            /*@g*/acts.Add(() => T("lam"));
        }
        T((acts.Count > 1 && ReferenceEquals(acts[0], acts[1])).ToString() + acts.Count);
    }
    static void Main()
    {
        foreach (var c in new[] { true, false }) { A(c); B(c); C(c); D(c); E(c); F(c); G(c); }
    }
}
