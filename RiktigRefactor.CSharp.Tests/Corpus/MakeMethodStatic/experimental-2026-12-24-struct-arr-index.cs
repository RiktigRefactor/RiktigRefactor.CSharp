// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int X; public int /*@a*/Get(int a) { X += a; return X; } }
class P
{
    static void Main()
    {
        var arr = new S[3];
        int i = 0;
        Console.WriteLine(arr[i++].Get(i++) + " " + i + arr[0].X + arr[1].X);
    }
}
