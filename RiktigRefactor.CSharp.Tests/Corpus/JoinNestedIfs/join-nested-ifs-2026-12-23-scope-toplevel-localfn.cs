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
L();
Console.WriteLine(G.x);
void L() { x = 5; }
static class G { public static int x = 100; public static bool Yes() => Environment.TickCount64 != -5; public static object O() => 7; }
