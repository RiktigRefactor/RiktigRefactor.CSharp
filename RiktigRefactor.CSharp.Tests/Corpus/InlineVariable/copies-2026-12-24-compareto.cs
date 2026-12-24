// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int c = 1;
    static int Next() => ++c;
    static void Main()
    {
        var /*@a*/value = c;
        Console.WriteLine(value.CompareTo(Next()));
    }
}
