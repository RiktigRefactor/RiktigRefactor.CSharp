// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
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
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        } /* note
        more */
        /*@b*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        } /* note */ /* again
        more */ T("next");
        /*@d*/if (c)
        {
            x++;
            T(x); /* a
            b */
        }
        else
        {
            x--;
            T(x); /* a
            b */
        }
        /*@e*/if (c)
        {
            x++; /* a
            b */
            T(x);
        }
        else
        {
            x--; /* a
            b */
            T(x);
        }
        /*@f*/if (c)
        {
            x++;
            /* a
            b */ T(x);
        }
        else
        {
            x--;
            /* a
            b */ T(x);
        }
        /*@g*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        } // tail \
        T("end");
    }
}
