// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@kept*/A(int x) => x == 0 ? 0 : B(x - 1) + 1;
    static int /*@a*/B(int x) => x == 0 ? 0 : A(x - 1) + 1;
    static void Main()
    {
        Console.WriteLine(B(3) + A(2));
    }
}
