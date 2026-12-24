// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int A(byte x) => 100;
    static int /*@kept*/A(int x) => 1;
    static int /*@a*/B(int x) => 1;
    static void Main()
    {
        Console.WriteLine(B((byte)1) + A(1));
    }
}
