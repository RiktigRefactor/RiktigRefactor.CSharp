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
        var a0 = 3;
        var /*@a*/value = a0 - 1;
        Console.WriteLine(10 - value);
    }
}
