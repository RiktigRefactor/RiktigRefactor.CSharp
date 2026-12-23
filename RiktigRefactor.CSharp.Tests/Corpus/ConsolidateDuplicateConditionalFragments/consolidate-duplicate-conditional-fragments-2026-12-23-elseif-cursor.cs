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
        for (int i = 0; i < 3; i++)
        {
            if (i == 0) { T("zero"); }
            else /*@a*/if (c) { x++; T(x); }
            else { x += 2; T(x); }
        }
        for (int i = 0; i < 3; i++)
        {
            if (i == 0) { T("zero"); T(x); }
            else /*@b*/if (c) { x++; T(x); }
            else { x += 2; T(x); }
        }
        for (int i = 0; i < 3; i++)
        {
            if (i == 0) { T("zero"); T(x); }
            else { /*@d*/if (c) { x++; T(x); }
            else { x += 2; T(x); } }
        }
    }
}
