// ATTACK a -
// ATTACK b -
// ATTACK d -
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
        {
            x += 1;
            goto L;
        }
        else
        {
            x += 2;
            goto L;
        }
        L:
        T(x);
        /*@b*/if (x < 5)
        {
            x += 1;
            T(x);
        }
        else
        {
            x += 2;
            T(x);
        }
        M: T("m");
        if (x < 8) { x += 3; goto M; }
        /*@d*/if (c)
        {
            x += 1;
            T(x);
        }
        else
        {
            x += 2;
            T(x);
        }
        N:
        if (x++ < 12) goto N;
        T(x);
    }
}
