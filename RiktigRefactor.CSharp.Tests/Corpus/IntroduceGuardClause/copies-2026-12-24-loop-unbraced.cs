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
        for (var i = 0; i < 3; i++)
        {
            /*@a*/if (i > 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}
