// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int V; public void Bump() => V++; }
class P
{
    static S s;
    static ref S G() => ref s;
    static S F() => G();
    static void Main()
    {
        /*@a*/F().Bump();
        Console.WriteLine(s.V);
    }
}
