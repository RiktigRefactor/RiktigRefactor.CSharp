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
        var p = 1;
        Action inc = () => p++;
        {
            var /*@a*/value = p;
            inc();
            Console.WriteLine(value);
        }
    }
}
