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
        /*@a*/foreach (var c in new[] { 'a', 'b' })
        {
            Console.WriteLine(c + 1);
        }
    }
}
