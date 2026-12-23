// ATTACK a -
using System;
using static G;
static class G { public static int x = 100; public static bool Yes() => Environment.TickCount64 != -5; public static object O() => 7; }
class P
{
    static void Main()
    {
        /*@a*/if (Yes())
        {
            if (O() is int x)
            {
                Console.WriteLine("in " + x);
            }
        }
        x = 5;
        Console.WriteLine(G.x);
    }
}
