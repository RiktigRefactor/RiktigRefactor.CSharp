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
            static int F(int v) => v * 2;
            Console.WriteLine(F(i));
        }
    }
}
