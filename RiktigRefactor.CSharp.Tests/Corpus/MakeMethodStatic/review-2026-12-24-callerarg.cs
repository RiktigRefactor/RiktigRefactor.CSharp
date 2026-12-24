// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Txt(object v, [CallerArgumentExpression("v")] string n = "") => n;
    string /*@a*/Name() => Txt(this);
    static void Main()
    {
        Console.WriteLine(new P().Name());
    }
}
