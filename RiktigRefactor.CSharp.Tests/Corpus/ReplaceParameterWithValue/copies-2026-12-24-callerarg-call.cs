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
    static string Sum(int /*@a*/x) { return "" + x; }
    static void Main()
    {
        Console.WriteLine(Txt(Sum(1)));
    }
}
