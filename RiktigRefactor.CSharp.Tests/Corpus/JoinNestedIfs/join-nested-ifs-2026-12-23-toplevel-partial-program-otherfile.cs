// ATTACK a -
using System;
X.i = 3;
/*@a*/if (X.A())
{
    if (X.Try(out var v))
    {
        Console.WriteLine("body " + v);
    }
}
Show();
//// FILE Other.cs
using System;
static class X
{
    public static int i;
    public static bool A() { System.Console.Write("A "); return (i & 1) != 0; }
    public static bool B() { System.Console.Write("B "); return (i & 2) != 0; }
    public static bool Try(out int v) { v = i; return i > 1; }
}
partial class Program { static int v = 50; static void Show() { v++; Console.WriteLine(v); } }
