// ATTACK a -
// ATTACK b -
// ATTACK c -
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

        int x = 0;
        /*@a*/if (c)
            T(x);
        else
            T(x);
        /*@b*/if (c) { x++; T(x); }
        else T(x);
        /*@c*/if (c) T(x);
        else { x++; T(x); }
    }
}
