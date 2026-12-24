// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static bool T() => true;
    static void Main()
    {
        if (/*@a*/T())
        {
            Console.WriteLine("t");
        }
        else
        {
            Console.WriteLine("f");
        }
    }
}
