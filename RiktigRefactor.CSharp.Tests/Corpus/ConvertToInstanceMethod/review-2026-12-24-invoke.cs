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
        try { Console.WriteLine(typeof(P).GetMethod("Twice").Invoke(null, new object[] { new P() })); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
