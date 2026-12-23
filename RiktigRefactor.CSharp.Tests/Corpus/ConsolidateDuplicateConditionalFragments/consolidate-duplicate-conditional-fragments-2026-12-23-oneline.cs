// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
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
        /*@a*/if (c) { x++; T(x); } else { x--; T(x); } // T(x) done
        /*@b*/if (c) { x++; T(x); } else { x--; T(x); } T("next");
        /*@d*/if (c) { x++; T(x); } else { x--; T(x); } /* c1 */ T("next2"); // c2
        /*@e*/if (c) { x++; T(x); /* in */ } else { x--; T(x); /* in */ } /* c1
          c2 */ T("next3");
        /*@f*/if (c) { T(x); } else { T(x); }
        /*@g*/if (c) { T(x); } else { T(x); } // tail
        do { /*@h*/if (c) { x++; T(x); } else { x--; T(x); } } while (x < -5);
        { /*@i*/if (c) { x++; T(x); } else { x--; T(x); } }
        T("end");
    }
}
