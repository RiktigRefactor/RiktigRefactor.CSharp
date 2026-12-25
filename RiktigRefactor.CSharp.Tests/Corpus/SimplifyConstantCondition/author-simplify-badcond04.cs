// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if ((object)"a" == "a")
        {
            Console.WriteLine(1);
        }
        else
        {
            Console.WriteLine(2);
        }
    }
    const int K = 1;
}
