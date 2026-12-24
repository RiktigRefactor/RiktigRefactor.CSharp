// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static IEnumerable<int> /*@kept*/A(int x) { yield return x; }
    static IEnumerable<int> /*@a*/B(int x) { yield return x; }
    static void Main()
    {
        Console.WriteLine(B(1).First() + A(2).First());
    }
}
