// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
static void T(int _, Action a) {
        /*@a*/if (_ == 1) { Console.WriteLine("one"); a(); }
        if (_ == 2) { Console.WriteLine("two"); }
}
    static void Main()
    {
T(1, () => { });
    }
}
