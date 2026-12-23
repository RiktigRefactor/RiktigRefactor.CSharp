// ATTACK a -
using System;
class P
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
    static void Main()
    {
        int x = 100;
        void L()
        {
            /*@a*/if (Yes())
            {
                if (O() is int x)
                {
                    Console.WriteLine("in " + x);
                }
            }
            x = 5;
        }
        L();
        Console.WriteLine(x);
    }
}
