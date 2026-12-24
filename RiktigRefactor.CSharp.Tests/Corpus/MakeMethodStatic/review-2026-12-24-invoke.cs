// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    public int /*@a*/Twice() => 2;
    static void Main()
    {
        Console.WriteLine(new P().Twice());
        try { Console.WriteLine(typeof(P).GetMethod("Twice").Invoke(new P(), null)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
