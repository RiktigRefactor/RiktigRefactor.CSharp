// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    int f;
    Action /*@a*/Make(int a) => () => Console.Write(f + a);
    static void Main()
    {
        var p = new P();
        Console.WriteLine(p.Make(1) == p.Make(1));
    }
}
