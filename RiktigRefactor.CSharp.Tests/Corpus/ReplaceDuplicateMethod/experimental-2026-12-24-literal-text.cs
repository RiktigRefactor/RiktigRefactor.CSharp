// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string /*@kept*/A() => "a\u0062";
    static string /*@a*/B() => "ab";
    static void Main()
    {
        Console.WriteLine(B() + A());
    }
}
