// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
static async System.Threading.Tasks.Task It(int v) { Action a = () => { };
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
 /*@b*/if (v == 1) { await System.Threading.Tasks.Task.Yield(); } if (v == 2) { Console.WriteLine("two"); } }
    static void Main()
    {
It(1).Wait();
    }
}
