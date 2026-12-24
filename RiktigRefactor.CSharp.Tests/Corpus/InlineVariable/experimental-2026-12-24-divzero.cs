// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main()
    {
        var /*@a*/value = 0;
        try { Console.WriteLine(1 / value); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
