// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    string /*@a*/Name(int x) => "i" + x;
    static string Name(object p, int x) => "s" + x;
    static void Main()
    {
        Console.WriteLine(new P().Name(1));
        Console.WriteLine(Name(new P(), 2));
    }
}
