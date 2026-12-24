// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string /*@kept*/A<T>(T x) where T : struct => x.ToString();
    static string /*@a*/B<T>(T x) where T : IFormattable => x.ToString();
    static void Main()
    {
        Console.WriteLine(B(3) + A(1));
    }
}
