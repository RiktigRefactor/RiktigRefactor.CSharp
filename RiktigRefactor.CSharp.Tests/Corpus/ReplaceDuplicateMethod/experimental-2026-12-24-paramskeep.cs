// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@kept*/A(params object[] x) => x.Length;
    static int /*@a*/B(object[] x) => x.Length;
    static void Main()
    {
        Console.WriteLine(B(new object[]{1,2}) + A(1));
    }
}
