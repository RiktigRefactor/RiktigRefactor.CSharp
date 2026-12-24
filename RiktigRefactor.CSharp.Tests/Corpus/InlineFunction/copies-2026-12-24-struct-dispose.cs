// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S : IDisposable { public int V; public void Dispose() => V++; }
class P
{
    static S s;
    static S F() => s;
    static void Main()
    {
        /*@a*/F().Dispose();
        Console.WriteLine(s.V);
    }
}
