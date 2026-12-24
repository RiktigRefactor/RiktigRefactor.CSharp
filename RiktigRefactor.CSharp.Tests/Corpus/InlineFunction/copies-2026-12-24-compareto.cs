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
    static int F() => c;
    static void Main()
    {
        Console.WriteLine(/*@a*/F().CompareTo(Next()));
    }
}
