// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main()
    {
        if (/*[a*/int.TryParse("3", out var q)/*]a*/) { }
        Console.WriteLine(1);
    }
}
