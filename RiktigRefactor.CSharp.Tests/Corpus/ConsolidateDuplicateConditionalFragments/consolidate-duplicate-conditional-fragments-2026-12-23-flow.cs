// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Main()
    {
        Run(true); try { Run(false); } catch (Exception e) { T(e.Message); }
    }
    static void Run(bool c)
    {

        string? s = c ? "abc" : null;
        /*@a*/if (s != null)
        {
            T("t");
            T(s.Length);
        }
        else
        {
            s = "";
            T(s.Length);
        }
        int v;
        /*@b*/if (c)
        {
            v = 1;
            T(v);
        }
        else
        {
            v = 2;
            T(v);
        }
        int w;
        /*@d*/if (true)
        {
            w = 1;
            T(w);
        }
        else
        {
            T(w);
        }
        int z;
        /*@e*/if (false)
        {
            T(z);
        }
        else
        {
            z = 1;
            T(z);
        }
        int y;
        /*@f*/if (c)
        {
            y = 1;
            T(y);
        }
        else
        {
            return;
            T(y);
        }
        int u;
        /*@g*/if (c)
        {
            u = 1;
            T(u = 5);
        }
        else
        {
            T(u = 5);
        }
        T(u);
        int q;
        /*@h*/if (c)
        {
            q = 1;
            T(q);
        }
        else
        {
            while (true) { if (v > 0) throw new Exception("x"); }
            T(q);
        }
        T("end");
    }
}
