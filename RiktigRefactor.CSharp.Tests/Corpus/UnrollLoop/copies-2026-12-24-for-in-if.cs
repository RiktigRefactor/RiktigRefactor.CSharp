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
            /*@a*/for (var i = 0; i < 2; i++)
            {
                Console.WriteLine(i);
            }
        else
            Console.WriteLine("no");
    }
}
