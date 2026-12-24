// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class D : IDisposable { public void Dispose() => Console.WriteLine("d"); }
class P
{
    static void Main()
    {
        var /*@a*/value = new D();
        using (value) { Console.WriteLine("in"); }
        Console.WriteLine("out");
    }
}
