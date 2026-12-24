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
    static string M(int c)
    {
        string v;
        if (c == 1)
        {
            v = Txt(c +
                1);
        }
        else
        {
            v = "b";
        }

        return /*@a*/v;
    }
    static void Main()
    {
        Console.WriteLine(M(1));
    }
}
