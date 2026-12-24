// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main()
    {
        var i = 0;
        do
        {
            i++;
            /*@a*/if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
        while (i < 5);
    }
}
