// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int c;
    static int Bump(int x) => c += x;
    static void Main()
    {
        /*@a*/Bump(3);
        Console.WriteLine(c);
    }
}
