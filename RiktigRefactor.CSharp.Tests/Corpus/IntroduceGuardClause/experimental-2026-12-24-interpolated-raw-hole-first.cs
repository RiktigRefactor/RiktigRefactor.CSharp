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
        var c = true;
        /*@a*/if (c)
        {
            var s = $"""
                {c}
                  {c}
                """;
            Console.WriteLine(s);
        }
    }
}
