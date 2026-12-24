// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    int f;
    Action /*@a*/Make() => () => Console.Write(this.f);
    static void Main()
    {
        var p = new P();
        Console.WriteLine(p.Make() == p.Make());
    }
}
