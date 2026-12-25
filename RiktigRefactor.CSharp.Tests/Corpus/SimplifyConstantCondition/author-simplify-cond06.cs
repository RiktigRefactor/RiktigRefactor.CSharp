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
        /*@a*/if ("a" != "b" && true)
        {
            Console.WriteLine(1);
        }
        else
        {
            Console.WriteLine(2);
        }
        var x = 0;
        while (x++ < 1)
            /*@b*/if ("a" != "b" && true) Console.WriteLine(3); else Console.WriteLine(4);
        if (x == 9) Console.WriteLine(9);
        else /*@c*/if ("a" != "b" && true) Console.WriteLine(5);
        else Console.WriteLine(6);
    }
}
