// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int V; public void Bump() => V++; }
class P
{
    static S[] arr = new S[1];
    static S F(int i) => arr[i];
    static void Main()
    {
        /*@a*/F(0).Bump();
        Console.WriteLine(arr[0].V);
    }
}
