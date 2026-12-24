// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int M(in int x, Action a) { a(); return x; }
    static void Main()
    {
        var count = 1;
        Action inc = () => count++;
        var /*@a*/value = count;
        Console.WriteLine(M(value, inc));
    }
}
