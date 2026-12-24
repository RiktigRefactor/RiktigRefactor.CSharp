// ATTACK a y,x
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    public int /*@a*/M(int x, int y) => x - y;
    static void Main()
    {
        Console.WriteLine(new P().M(1, 2));
        Console.WriteLine(((dynamic)new P()).M(4, 5));
    }
}
