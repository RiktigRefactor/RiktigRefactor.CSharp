// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static int Q { get { Console.WriteLine("Q"); return 1; } }
    static void Main()
    {
        Console.WriteLine(Q + /*[a*/Side(1)/*]a*/);
    }
}
