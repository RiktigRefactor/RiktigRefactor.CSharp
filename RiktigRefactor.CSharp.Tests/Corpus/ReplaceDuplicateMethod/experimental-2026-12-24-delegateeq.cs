// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static Action f = B, g = B;
    static void /*@kept*/A() { }
    static void /*@a*/B() { }
    static void Main()
    {
        Console.WriteLine((f == g));
    }
}
