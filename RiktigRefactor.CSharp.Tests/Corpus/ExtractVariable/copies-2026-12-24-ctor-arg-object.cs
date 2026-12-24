// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static void Main()
    {
        var x = new List<int>(/*[a*/Side(2)/*]a*/) { Side(3) };
    }
}
