// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@kept*/A(int x) => x; // one
    static int /*@a*/B(int x) => x; // two
    static void Main()
    {
        Console.WriteLine(B(3) + A(1));
    }
}
