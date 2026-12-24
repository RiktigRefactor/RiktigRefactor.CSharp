// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int count = 1;
    static int M(in int x) { count++; return x; }
    static int Get() => count;
    static void Main()
    {
        var /*@a*/value = count;
        Console.WriteLine(M(value));
    }
}
