// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        #if !DEBUG
        /*@a*/if (true)
        {
            Console.WriteLine(1);
        }
        #endif
        Console.WriteLine(3);
    }
}
