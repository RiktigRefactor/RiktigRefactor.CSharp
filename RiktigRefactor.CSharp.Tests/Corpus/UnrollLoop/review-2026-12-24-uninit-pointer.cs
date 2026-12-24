// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static unsafe void Set(int* p, int v) { if (v == 0) { *p = 42; } }
    static unsafe void Main()
    {
        /*@a*/for (var i = 0; i < 3; i++)
        {
            int y;
            Set(&y, i);
            Console.WriteLine(y);
        }
    }
}
