// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        int a = 1;
        /*@a*/if (true) { }
        /*@b*/if (true) ;
        /*@c*/if (true) { ; }
        while (a++ < 3) /*@d*/if (false) a = 9;
        do /*@e*/if (true) { } while (a++ < 9);
        Console.WriteLine(a);
        /*@f*/if (false) { a = 1; } else { }
        if (a > 1) /*@g*/if (true) { }
        else Console.WriteLine("x");
    }
}
