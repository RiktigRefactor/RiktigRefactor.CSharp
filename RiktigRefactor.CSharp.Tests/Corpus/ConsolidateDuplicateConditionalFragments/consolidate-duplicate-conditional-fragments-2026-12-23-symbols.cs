// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);
static string n0 = "field"; static int q0 = 9; static int x = 0;
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        object o = c ? 5 : "s";
        /*@a*/if (c)
        {
            int v = 1;
            T(v);
        }
        else
        {
            int v = 2;
            T(v);
        }
        /*@b*/if (c)
        {
            var v = 1;
            T(v + 1);
        }
        else
        {
            var v = "x";
            T(v + 1);
        }
        /*@d*/if (c)
        {
            void L() => T("L1");
            L();
        }
        else
        {
            void L() => T("L2");
            L();
        }
        /*@e*/if (c)
        {
            const int K = 1;
            T(K);
        }
        else
        {
            const int K = 2;
            T(K);
        }
        /*@f*/if (c)
        {
            if (o is int n) { }
            T(n0);
        }
        else
        {
            if (o is string n) { }
            T(n0);
        }
        /*@g*/if (c)
        {
            T("t");
            T(n0);
        }
        else if (o is not string n0)
        {
            n0 = "z";
            T(n0);
        }
        else
        {
            T(n0);
        }
        /*@h*/if (!(o is int m))
        {
            m = -1;
            T(m);
        }
        else
        {
            m++;
            T(m);
        }
        T(m);
        /*@i*/if (c)
        {
            int k = 0;
            X: k++;
            if (k < 3) goto X;
        }
        else
        {
            int k = 0;
            X: k++;
            if (k < 3) goto X;
        }
        /*@j*/if (c)
        {
            X: T("x");
            if (x++ < 3) goto X;
        }
        else
        {
            X: T("y");
            if (x++ < 3) goto X;
        }
        /*@k*/if (c)
        {
            dynamic v = 1;
            T(v + 1);
        }
        else
        {
            dynamic v = "x";
            T(v + 1);
        }
        dynamic dy = c ? 1 : "x";
        /*@l*/if (c)
        {
            x++;
            T(dy + 1);
        }
        else
        {
            x--;
            T(dy + 1);
        }
        /*@m*/if (c)
        {
            foreach (var q in new[] { 1 }) T(q);
            T(q0);
        }
        else
        {
            var q0 = 5;
            T(q0);
        }
        /*@n*/if (c)
        {
            T("t");
            T(x);
        }
        else
        {
            int x = 5;
            T(x);
        }
        /*@o*/if (c)
        {
            T("t");
            T(nameof(x));
        }
        else
        {
            T("f"); { int x = 5; }
            T(nameof(x));
        }
        T("end");
    }
}
