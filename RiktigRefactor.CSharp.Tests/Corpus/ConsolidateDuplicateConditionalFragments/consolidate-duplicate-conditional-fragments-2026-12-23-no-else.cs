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
        /*@a*/if (c) { x++; T(x); }
        T(x);
        /*@b*/if (c) { x++; T(x); } else { }
        /*@d*/if (c) { } else { }
        /*@e*/if (c) { T(x); } else { ; }
        /*@f*/if (c) { T(x); ; } else { T(x + 1); ; }
        /*@g*/if (c) { T(x); } else { T(x); T(x); }
        T("end");
    }
}
