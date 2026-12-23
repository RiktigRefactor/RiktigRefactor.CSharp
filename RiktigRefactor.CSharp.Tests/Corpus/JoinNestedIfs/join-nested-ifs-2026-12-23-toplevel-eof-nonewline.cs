// ATTACK a -
using System;
//// FILE Other.cs
static class X
{
    public static int i;
    public static bool A() { System.Console.Write("A "); return (i & 1) != 0; }
    public static bool B() { System.Console.Write("B "); return (i & 2) != 0; }
    public static bool Try(out int v) { v = i; return i > 1; }
}
//// FILE Main.cs
using System;
X.i = 3;
/*@a*/if (X.A())
    if (X.B())
        Console.WriteLine("body");