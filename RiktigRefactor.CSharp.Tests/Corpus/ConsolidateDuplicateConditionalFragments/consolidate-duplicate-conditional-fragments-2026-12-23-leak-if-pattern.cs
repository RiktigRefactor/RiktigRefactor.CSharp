// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static string n = "field";
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        object o = 7;
        /*@a*/if (c)
        {
            T("t");
            if (o is int n) T(n);
        }
        else
        {
            T("f");
            if (o is int n) T(n);
        }
        T(n);
    }
}
