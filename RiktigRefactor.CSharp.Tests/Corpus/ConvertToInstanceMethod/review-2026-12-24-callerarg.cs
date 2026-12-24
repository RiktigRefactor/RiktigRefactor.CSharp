// ATTACK a p
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Txt(object v, [CallerArgumentExpression("v")] string n = "") => n;
    static string /*@a*/Name(P p) => Txt(p);
    static void Main()
    {
        Console.WriteLine(Name(new P()));
    }
}
