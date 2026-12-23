// ATTACK a -
// ATTACK b -
// ATTACK d -
#define YES
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    [System.Diagnostics.Conditional("NOPE")] static void Log(int v) => T("log" + v);
    [System.Diagnostics.Conditional("YES")] static void On(int v) => T("on" + v);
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
            Log(x++);
        }
        else
        {
            x--;
            Log(x++);
        }
        T(x);
        /*@b*/if (c)
        {
            x++;
            On(x++);
        }
        else
        {
            x--;
            On(x++);
        }
        T(x);
        /*@d*/if (c)
        {
            x++;
            System.Diagnostics.Debug.Assert(x++ > -100);
        }
        else
        {
            x--;
            System.Diagnostics.Debug.Assert(x++ > -100);
        }
        T(x);
    }
}
