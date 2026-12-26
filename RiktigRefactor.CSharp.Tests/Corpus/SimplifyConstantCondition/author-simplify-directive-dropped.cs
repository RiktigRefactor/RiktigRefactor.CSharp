// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (false)
        {
        #pragma warning disable CS0168
            Console.WriteLine(1);
        }
        Console.WriteLine(2);
    }
}
