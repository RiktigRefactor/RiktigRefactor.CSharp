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
    static S F(int b) => b switch { 1 => s, _ => default };
    static void Main()
    {
        /*@a*/F(1).Bump();
        Console.WriteLine(s.V);
    }
}
