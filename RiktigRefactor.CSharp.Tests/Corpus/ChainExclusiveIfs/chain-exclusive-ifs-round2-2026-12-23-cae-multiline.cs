// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static void M(Action a, [CallerArgumentExpression(nameof(a))] string s = "") { Console.WriteLine(s.Length); a(); }

    static void Main()
    {

        M(() =>
        {
            var v = 1;
            /*@a*/if (v == 1)
            {
                Console.WriteLine("one");
            }
            if (v == 2)
            {
                Console.WriteLine("two");
            }
        });

    }
}
