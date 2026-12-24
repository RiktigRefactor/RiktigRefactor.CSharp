// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    void V() { }
    Action /*@a*/Make() => V;
    static void Main()
    {
        var p = new P();
        Console.WriteLine(p.Make() == p.Make());
    }
}
