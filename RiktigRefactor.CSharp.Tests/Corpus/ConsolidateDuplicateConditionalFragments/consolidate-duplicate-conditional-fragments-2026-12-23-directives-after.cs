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
#if true
        /*@a*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
#else
        T("no");
#endif
        /*@b*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
#if NOPE
        T("no");
#endif
#if !NOPE
        /*@d*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
#endif
#region r
        /*@e*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
#endregion
#pragma warning disable CS0168
        /*@f*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
#pragma warning restore CS0168
#nullable disable
        /*@g*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
#nullable restore
        T("end");
    }
}
