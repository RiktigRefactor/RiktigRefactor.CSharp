// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct T { public S s; } struct S { public int V; public void Bump() => V++; }
class P
{
    static T t;
    static S F() => t.s;
    static void Main()
    {
        /*@a*/F().Bump();
        Console.WriteLine(t.s.V);
    }
}
