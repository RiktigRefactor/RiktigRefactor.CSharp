// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (18446744073709551615 > 0)
        {
            Console.WriteLine(1);
        }
        else
        {
            Console.WriteLine(2);
        }
        var x = 0;
        while (x++ < 1)
            /*@b*/if (18446744073709551615 > 0) Console.WriteLine(3); else Console.WriteLine(4);
        if (x == 9) Console.WriteLine(9);
        else /*@c*/if (18446744073709551615 > 0) Console.WriteLine(5);
        else Console.WriteLine(6);
    }
}
