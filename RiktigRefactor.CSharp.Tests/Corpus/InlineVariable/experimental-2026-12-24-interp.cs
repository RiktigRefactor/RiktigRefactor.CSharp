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
        var a0 = true;
        var /*@a*/value = a0 ? 1 : 2;
        Console.WriteLine($"{value}");
    }
}
