// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static bool args0 = false;
    static void Main()
    {
        var c = args0;
        if (c)
            /*@a*/foreach (var i in new[] { 1, 2 })
            {
                Console.WriteLine(i);
            }
    }
}
