// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int n = 100;
    static bool G(out int v) { v = 7; return true; }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            T("t");
            switch (G(out var n)) { default: T(n); break; }
        }
        else
        {
            T("f");
            switch (G(out var n)) { default: T(n); break; }
        }
        T(n);
    }
}
