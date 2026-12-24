// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Txt(object v, [CallerArgumentExpression("v")] string n = "") => n;
    static string Who([CallerMemberName] string n = "") => n;

    static void Main()
    {
        /*@a*/for (var i = 0; i < 2; i++)
        {
            Console.WriteLine(Txt(i +
                1));
        }
    }
}
