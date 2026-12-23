// ATTACK a -
using System;
class P
{
    static int x = 100;
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
    class Inner
    {
        public static void Go()
        {
            /*@a*/if (Yes())
                if (O() is int x)
                    Console.WriteLine("in " + x);
            x = 5;
        }
    }
    static void Main()
    {
        Inner.Go();
        Console.WriteLine(P.x);
    }
}
