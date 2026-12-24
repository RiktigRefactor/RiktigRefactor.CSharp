// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(string s) => s?.Trim();
    static void Main()
    {
        Console.WriteLine(/*@a*/F(null) + "!");
    }
}
