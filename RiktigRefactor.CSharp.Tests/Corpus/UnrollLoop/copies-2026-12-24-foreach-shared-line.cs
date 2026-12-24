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
        Console.Write("a"); /*@a*/foreach (var i in new[] { 1, 2 }) { Console.WriteLine(i); } Console.Write("b");
    }
}
