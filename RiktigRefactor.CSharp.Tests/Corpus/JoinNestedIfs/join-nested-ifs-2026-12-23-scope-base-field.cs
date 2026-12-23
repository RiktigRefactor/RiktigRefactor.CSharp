// ATTACK a -
using System;
class B { public static int x = 100; }
class P : B
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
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
        Console.WriteLine(B.x);
    }
}
