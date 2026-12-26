// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        int a = 0;
        /*@a*/if (true) { a++; // one
        } a++; Console.WriteLine(a);
        /*@b*/if (true) { // first
            a++; // two
            // last
        } // after
        Console.WriteLine(a);
        if (a == 0) { } // chain
        else /*@c*/if (false) { a--; } // tail
        Console.WriteLine(a);
        /*@d*/if (false) { a = 0; } else { a = 7; /* z */ } Console.WriteLine(a);
    }
}
