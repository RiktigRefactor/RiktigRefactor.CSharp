// ATTACK a -
using System;
static class Sum { public static int Of(int a) => a + 1000; }
class P
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
    static void Main()
    {
        /*@a*/if (Yes())
        {
            if (O() is int Sum)
            {
                Console.WriteLine("in " + Sum);
            }
        }
        Console.WriteLine(global::Sum.Of(1) + typeof(Sum).Name);
        Console.WriteLine(default(Type) is null);
    }
}
