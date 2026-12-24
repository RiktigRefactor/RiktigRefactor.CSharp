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
        /*@a*/for (var i = 0; i < 2; i++)
        {
            Console.WriteLine($"""
                a{i}
                  b
                """);
        }
    }
}
