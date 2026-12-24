// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static P static_ { get { Console.WriteLine("get"); return new P(); } }
    int V;
    static void Main()
    {
        static_.V = /*[a*/Side(1)/*]a*/;
        Console.WriteLine(static_.V);
    }
}
