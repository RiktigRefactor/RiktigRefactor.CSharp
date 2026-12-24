// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(int /*@a*/x, params object[] r) { return r == null ? "null" : r.Length.ToString(); }
    static void Main()
    {
        Console.WriteLine(F(5, null));
    }
}
