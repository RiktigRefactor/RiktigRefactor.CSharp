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

        for (int i = 0; i < 4; i++)
        {
            int x = i;
            /*@a*/if (i == 0) { x += 10; T(x); }
            else if (i == 1) { x += 20; T(x); }
            else if (c) { x += 30; T(x); }
            else { x += 40; T(x); }
            /*@b*/if (i == 0) { x += 10; T(x); }
            else if (i == 1) { x += 20; T(x); }
            else if (c) { x += 30; T(x); }
            /*@d*/if (i == 0) { x += 10; T(x); }
            else if (i == 1) { x += 20; }
            else { x += 30; T(x); }
            /*@e*/if (i == 0) { x += 10; T(x); }
            else { if (i == 1) { x += 20; T(x); } else { x += 30; T(x); } }
            /*@f*/if (i == 0) { x += 10; T(x); }
            else if (i == 1) { x += 20; T(x); } else T(x);
            /*@g*/if (i == 0) { x += 10; T(x); }
            else if (i == 1) { if (c) { T(x); } } else { T(x); }
        }
    }
}
