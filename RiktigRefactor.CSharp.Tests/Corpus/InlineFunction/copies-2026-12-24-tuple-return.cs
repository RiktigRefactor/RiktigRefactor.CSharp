// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static (int a, int b) F(int x) => (x, x);
    static void Main()
    {
        Console.WriteLine(/*@a*/F(5).a);
    }
}
