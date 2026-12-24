// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static unsafe void T(int i)
    {
        System.Net.HttpStatusCode v = (System.Net.HttpStatusCode)(300 + i);
        
        /*@a*/if (v == System.Net.HttpStatusCode.MultipleChoices) { Console.WriteLine("first");  }
        if (v == System.Net.HttpStatusCode.Ambiguous) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
