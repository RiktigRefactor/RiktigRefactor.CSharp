// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@kept*/A(int[] x) => x.Length;
    static int /*@a*/B(params int[] x) => x.Length;
    static void Main()
    {
        Console.WriteLine(B(new[]{1}) + B(1, 2) + A(null ?? new int[0]));
    }
}
