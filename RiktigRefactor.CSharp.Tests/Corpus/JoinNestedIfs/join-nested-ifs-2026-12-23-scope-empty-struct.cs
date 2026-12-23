// ATTACK a -
using System;
struct E { public void M() => Console.WriteLine("E.M"); }
static class x { public static void M() => Console.WriteLine("static x.M"); }
class P
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => new E();
    static void Main()
    {
        /*@a*/if (Yes())
        {
            if (O() is E x)
            {
                Console.WriteLine("in");
            }
        }
        x.M();
    }
}
