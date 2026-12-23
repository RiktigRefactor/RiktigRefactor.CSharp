// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);
static string n0 = "field";
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            L: int v = 1;
            T(v);
        }
        else
        {
            L: int v = 2;
            T(v);
        }
        /*@b*/if (c)
        {
            L: void F() => T("F1");
            F();
        }
        else
        {
            L: void F() => T("F2");
            F();
        }
        /*@d*/if (c)
        {
            L: const int K = 1;
            T(K);
        }
        else
        {
            L: const int K = 2;
            T(K);
        }
        /*@e*/if (c)
        {
            T("t");
            L: M: ;
        }
        else
        {
            T("f");
            L: M: ;
        }
        /*@f*/if (c)
        {
            L: if (new object() is string n) { }
            T(n0);
        }
        else
        {
            T(n0);
        }
    }
}
