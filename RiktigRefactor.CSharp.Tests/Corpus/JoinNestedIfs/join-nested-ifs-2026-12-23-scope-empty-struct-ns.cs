// ATTACK a -
using System;
struct E { public F y => default; }
struct F { public void M() => Console.WriteLine("E.y.M"); }
namespace x { static class y { public static void M() => Console.WriteLine("ns x.y.M"); } }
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
        x.y.M();
        global::x.y.M();
    }
}
