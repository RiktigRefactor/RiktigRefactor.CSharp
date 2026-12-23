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
#if true
            T(x);
#endif
        }
        else
        {
            x--;
            T(x);
        }
        /*@b*/if (c)
        {
#region a
            x++;
#endregion
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
        /*@d*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
#pragma warning disable CS0168
            T(x);
#pragma warning restore CS0168
        }
        /*@e*/if (c)
        {
            x++;
            T(x);
        }
#if true
        else
        {
            x--;
            T(x);
        }
#endif
        /*@f*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
#if NOPE
            T(x);
#endif
        }
        /*@g*/if (
#if true
            c
#else
            !c
#endif
            )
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
