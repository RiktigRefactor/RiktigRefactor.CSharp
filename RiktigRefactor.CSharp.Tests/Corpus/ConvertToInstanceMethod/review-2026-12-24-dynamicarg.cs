// ATTACK a p
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    public static int /*@a*/Twice(P p) => 2;
    static void Main()
    {
        Console.WriteLine(Twice(new P()));
        dynamic d = new P();
        try { Console.WriteLine(Twice(d)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
