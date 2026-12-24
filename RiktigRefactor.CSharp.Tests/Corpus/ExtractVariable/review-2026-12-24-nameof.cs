// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    int x;
    static void Main()
    {
        P p = null;
        Console.WriteLine(nameof(/*[a*/p.x/*]a*/));
    }
}
