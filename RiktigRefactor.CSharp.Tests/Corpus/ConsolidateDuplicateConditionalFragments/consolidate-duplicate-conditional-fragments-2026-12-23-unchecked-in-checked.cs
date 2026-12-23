// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int a = int.MaxValue, x = 0;
        try { checked {
        /*@a*/if (c) unchecked
        {
            T("t");
            x = a + 1;
        }
        else unchecked
        {
            T("f");
            x = a + 1;
        }
        } } catch (OverflowException) { T("ovf"); }
        T(x);
    }
}
