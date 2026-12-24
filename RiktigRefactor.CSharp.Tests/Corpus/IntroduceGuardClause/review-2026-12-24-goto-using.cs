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
        var list = new List<Func<int>>();
        var i = 0;
        top:
        i++;
        /*@a*/if (i < 4)
        {
            using var b = new D("b" + i);
            if (i < 3)
            {
                goto top;
            }
            Console.WriteLine("body");
        }
    }
}
