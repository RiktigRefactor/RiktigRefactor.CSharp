// ATTACK a x:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Txt(object v, [CallerArgumentExpression("v")] string n = "") => n;
    static string Who([CallerMemberName] string n = "") => n;
    static string /*@a*/Sum(int x) => "" + x;
    static void Main()
    {
        Console.WriteLine(Txt(Sum(1)));
    }
}
