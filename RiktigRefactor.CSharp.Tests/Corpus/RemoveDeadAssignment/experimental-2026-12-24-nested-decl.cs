// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }

    static void Main()
    {
        int x;
        if (Side(1) == 1)
        {
            /*@a*/x = 5;
        }
        Console.WriteLine("e");
    }
}
