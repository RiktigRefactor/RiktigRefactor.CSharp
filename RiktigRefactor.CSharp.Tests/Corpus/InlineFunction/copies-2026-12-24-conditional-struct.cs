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
    static S F(bool b) => b ? s : s;
    static void Main()
    {
        /*@a*/F(true).Bump();
        Console.WriteLine(s.V);
    }
}
