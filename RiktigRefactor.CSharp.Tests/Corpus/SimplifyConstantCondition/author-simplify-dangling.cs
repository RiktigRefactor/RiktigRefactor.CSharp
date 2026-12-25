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
        bool a = true, b = false;
        if (a)
            /*@a*/if (true) { if (b) Console.WriteLine(1); }
            else Console.WriteLine(2);
        else Console.WriteLine(3);
        if (a) if (b) Console.WriteLine(4); else /*@b*/if (false) Console.WriteLine(5);
        if (b) if (a) Console.WriteLine(6); else /*@c*/if (false) Console.WriteLine(7); else ; else Console.WriteLine(8);
        if (a) if (b) Console.WriteLine(9); else /*@d*/if (true) if (a) Console.WriteLine(10); else Console.WriteLine(11); else Console.WriteLine(12);
    }
}
