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
        var d = double.NaN;
        /*@a*/if (d < 1)
        {
            Console.WriteLine("lt");
        }
    }
}
