// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (true)
        {
            Console.WriteLine(1);
        }
        #if DEBUG
        else
        {
            Console.WriteLine(2);
        }
        #endif
        Console.WriteLine(3);
    }
}
