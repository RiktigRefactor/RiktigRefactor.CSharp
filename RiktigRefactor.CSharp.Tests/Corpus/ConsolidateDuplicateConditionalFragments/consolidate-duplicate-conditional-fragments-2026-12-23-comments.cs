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
            T(x); // same
        }
        else
        {
            x--;
            T(x); // same
        }
        /*@b*/if (c)
        {
            x++;
            T(x); // one
        }
        else
        {
            x--;
            T(x); // two
        }
        /*@d*/if (c)
        {
            x++;
            // lead
            T(x);
        }
        else
        {
            x--;
            // lead
            T(x);
            // trail
        } // after
        // next
        /*@e*/if (c)
        {
            x++; /* a */ T(x); /* b */
        }
        else
        {
            x--; /* a */ T(x); /* b */
        }
        /*@f*/if (c)
        {
            x++;
            T( /* i */ x);
        }
        else
        {
            x--;
            T(x);
        }
        /*@g*/if (c)
        {
            T(x);
            //}
        }
        else
        {
            T(x); //{
        } T("end");
    }
}
