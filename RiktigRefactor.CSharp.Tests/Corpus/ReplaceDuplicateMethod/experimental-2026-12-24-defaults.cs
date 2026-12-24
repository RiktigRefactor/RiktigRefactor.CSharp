// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@kept*/A(int x = 1) => x;
    static int /*@a*/B(int x = 2) => x;
    static void Main()
    {
        Console.WriteLine(B() + A());
    }
}
