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

        int x = 5;
        /*@a*/if (c) unsafe
        {
            T("t");
            T(sizeof(int) + x);
        }
        else unsafe
        {
            T("f");
            T(sizeof(int) + x);
        }
    }
}
