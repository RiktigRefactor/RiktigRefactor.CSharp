// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (true)
        {
            Show(1 +
                2);
        }
        /*@b*/if (false)
            Show(0);
        else
            Show(1 +
                2);
        /*@c*/if (true)
            Show(3 + 4);
    }
    static void Show(int x, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(x))] string s = "") => Console.WriteLine(s.Replace("\n", "|"));
}
