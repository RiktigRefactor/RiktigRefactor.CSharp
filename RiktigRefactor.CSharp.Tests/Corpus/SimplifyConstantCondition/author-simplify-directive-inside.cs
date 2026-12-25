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
        #if DEBUG
            Console.WriteLine(1);
        #endif
            Console.WriteLine(2);
        }
    }
}
