// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int F(int x) => x + 1;
    static void Main()
    {
        unchecked { Console.WriteLine(/*@a*/F(int.MaxValue)); }
    }
}
