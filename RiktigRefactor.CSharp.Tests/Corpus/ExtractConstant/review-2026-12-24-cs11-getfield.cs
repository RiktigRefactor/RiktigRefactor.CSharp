// ATTACK a Limit
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Twice(int n) => n * /*[a*/5/*]a*/;
    static void Main()
    {
        Console.WriteLine(Twice(2));
        Console.WriteLine(typeof(P).GetField("Limit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static) == null);
    }
}
