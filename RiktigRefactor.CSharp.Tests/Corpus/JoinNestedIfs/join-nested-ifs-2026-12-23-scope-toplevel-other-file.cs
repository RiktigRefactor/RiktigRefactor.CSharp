// ATTACK a -
using System;
using static G;
/*@a*/if (Yes())
{
    if (O() is int x)
    {
        Console.WriteLine("in " + x);
    }
}
C.Go();
Console.WriteLine(G.x);
//// FILE Other.cs
using System;
using static G;
static class C { public static void Go() { x = 5; } }
static class G { public static int x = 100; public static bool Yes() => Environment.TickCount64 != -5; public static object O() => 7; }
