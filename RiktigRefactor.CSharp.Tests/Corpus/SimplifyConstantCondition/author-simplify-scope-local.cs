// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        int n = 5;
        /*@a*/if (true)
        {
            int y = n;
            Console.WriteLine(y);
        }
        {
            int y = 3;
            Console.WriteLine(y);
        }
    }
}
