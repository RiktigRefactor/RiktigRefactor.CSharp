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

        int x = 0, cnt = 0;
        /*@a*/if (c) {
            x++;
            T(x);
        } else {
            x--;
            T(x);
        }
        /*@b*/if (c) {
            x++;
            T(x); }
        else {
            x--;
            T(x); }
        /*@d*/if (c)
        { x++;
            T(x);
        }
        else
        { x--;
            T(x);
        }
        /*@e*/if (c)
        { T(x);
        }
        else
        { T(x);
        }
        /*@f*/if (c) {
            T(x);
        } else if (x > 5) {
            T(x);
        } else {
            T(x);
        }
        { /*@g*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
        }
        if (x == 77) { } else { /*@h*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
        }
        switch (x)
        {
            default: /*@i*/if (c)
            {
                x++;
                T(x);
            }
            else
            {
                x--;
                T(x);
            }
            break;
        }
        L: /*@j*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
        if (++cnt < 3) goto L;
        /*@k*/if (c)
        {
            x++;
            T(x +
    1);
        }
        else
        {
            x--;
            T(x +
    1);
        }
        /*@l*/if (c)
        {
            x++;
            T(x)
            ;
        }
        else
        {
            x--;
            T(x)
            ;
        }
        /*@m*/if
            (c)
        {
            x++;

            T(x);

        }

        else

        {
            x--;

            T(x);

        }
        T("end");
    }
}
