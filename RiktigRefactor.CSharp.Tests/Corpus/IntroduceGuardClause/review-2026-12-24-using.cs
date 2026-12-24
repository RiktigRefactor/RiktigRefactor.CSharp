// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class D(string n) : IDisposable { public void Dispose() => Console.WriteLine(n); }
class P
{
    static void Main()
    {
        using var a = new D("a");
        var c = 1;
        /*@a*/if (c > 0)
        {
            using var b = new D("b");
            Console.WriteLine("body");
        }
    }
}
