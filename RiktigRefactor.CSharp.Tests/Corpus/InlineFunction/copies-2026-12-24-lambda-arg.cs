// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int F(Func<int> f) => f();
    static void Main()
    {
        Console.WriteLine(/*@a*/F(() => 3));
    }
}
