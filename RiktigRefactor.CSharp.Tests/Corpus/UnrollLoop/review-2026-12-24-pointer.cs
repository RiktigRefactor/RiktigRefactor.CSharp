// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static unsafe void Main()
    {
        /*@a*/for (var i = 0; i < 4; i++)
        {
            int* p = &i;
            (*p)++;
            Console.WriteLine(i);
        }
    }
}
