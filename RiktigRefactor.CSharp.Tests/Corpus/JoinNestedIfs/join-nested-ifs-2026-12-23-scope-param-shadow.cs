// ATTACK a -
using System;
class P
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
    static void M(ref int x)
    {
        int Local(int seed)
        {
            /*@a*/if (Yes())
            {
                if (O() is int x)
                {
                    Console.WriteLine("in " + x);
                }
            }
            return seed;
        }
        x = Local(5);
    }
    static void Main()
    {
        int v = 1;
        M(ref v);
        Console.WriteLine(v);
    }
}
