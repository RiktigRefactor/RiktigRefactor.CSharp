// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Txt(int v, [CallerArgumentExpression("v")] string n = "") => n;
    static string F(int q) => Txt(q);
    static void Main()
    {
        Console.WriteLine(/*@a*/F(3 + 4));
    }
}
