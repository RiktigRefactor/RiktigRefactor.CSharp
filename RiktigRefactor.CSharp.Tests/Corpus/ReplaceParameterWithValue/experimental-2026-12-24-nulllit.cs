// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(string /*@a*/x) { return x ?? "null"; }
    static void Main()
    {
        Console.WriteLine(F(null));
    }
}
