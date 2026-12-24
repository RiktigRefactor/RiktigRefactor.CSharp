// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    string /*@a*/Name(int x = 5, params int[] r) => x + "," + r.Length;
    static void Main()
    {
        Console.WriteLine(new P().Name() + new P().Name(2));
    }
}
