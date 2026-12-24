// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    string /*@a*/Get(int a) => "x";
    static void Main()
    {
        P p = null;
        Console.WriteLine(p?.Get(Side(1)) == null);
    }
}
