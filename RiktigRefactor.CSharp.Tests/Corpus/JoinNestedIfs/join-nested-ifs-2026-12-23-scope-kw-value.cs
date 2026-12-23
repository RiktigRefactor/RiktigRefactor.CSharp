// ATTACK a -
using System;
class P
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
    static void Main()
    {
        /*@a*/if (Yes())
        {
            if (O() is int value)
            {
                Console.WriteLine("in " + value);
            }
        }
        Console.WriteLine(nameof(Main));
    }
}
