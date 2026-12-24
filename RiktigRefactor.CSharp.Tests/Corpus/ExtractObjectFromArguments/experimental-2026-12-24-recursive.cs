// ATTACK a x,y:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int /*@a*/Sum(int x, int y) => x == 0 ? y : Sum(x - 1, y + 1);
    static void Main()
    {
        Console.WriteLine(Sum(3, 4));
    }
}
