// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int n;
    static int[] Get() { n++; Console.WriteLine("get" + n); return new[] { 1, 2 }; }
    static void Main()
    {
        var /*@a*/value = Get();
        foreach (var x in value) { Console.WriteLine(x); }
    }
}
