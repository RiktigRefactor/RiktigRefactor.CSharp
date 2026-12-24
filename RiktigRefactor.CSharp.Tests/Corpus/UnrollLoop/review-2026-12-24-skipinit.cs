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
        /*@a*/for (var i = 0; i < 3; i++)
        {
            Unsafe.SkipInit(out int y);
            if (i == 0)
            {
                y = 42;
            }
            Console.WriteLine(y);
        }
    }
}
