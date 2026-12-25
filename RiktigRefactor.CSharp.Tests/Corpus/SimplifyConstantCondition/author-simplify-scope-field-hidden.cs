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
            int.TryParse("5", out var y);
            Console.WriteLine(y);
        }
        Console.WriteLine(P.y);
        Console.WriteLine(y);
    }
    static int y = 42;
}
