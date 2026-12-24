// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int X; public void Bump() => X++; public int Next => ++X; }
class P
{
    static S[] s = new S[1];
    static S Get() => s[0];
    static void Main()
    {
        Console.WriteLine(/*@a*/Get() is { Next: 1 });
        Console.WriteLine(s[0].X);
    }
}
