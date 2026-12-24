// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int F() => 1;
    static void Main()
    {
        Console.WriteLine(F());
        var c = true;
        /*@a*/if (c)
        {
            int F() => 2;
            Console.WriteLine(F());
        }
    }
}
