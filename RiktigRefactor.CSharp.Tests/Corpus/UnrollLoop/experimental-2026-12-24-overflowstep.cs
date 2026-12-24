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
        /*@a*/for (var i = 2147483646; i <= 2147483647; i++)
        {
            Console.WriteLine(i);
            if (i < 0) break;
        }
    }
}
