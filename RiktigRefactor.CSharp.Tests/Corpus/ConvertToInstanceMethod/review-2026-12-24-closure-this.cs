// ATTACK a p
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    int f;
    static Action /*@a*/Make(P p) => () => Console.Write(p.f);
    static void Main()
    {
        var p = new P();
        Console.WriteLine(Make(p) == Make(p));
    }
}
