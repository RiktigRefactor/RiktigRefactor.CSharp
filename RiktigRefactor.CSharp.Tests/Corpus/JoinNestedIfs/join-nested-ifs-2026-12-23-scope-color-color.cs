// ATTACK a -
using System;
class x { public static void S() => Console.WriteLine("static S"); public void I() => Console.WriteLine("inst I"); }
class P
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => new x();
    static void Main()
    {
        /*@a*/if (Yes())
        {
            if (O() is x x)
            {
                x.I();
            }
        }
        x.S();
        var t = typeof(x);
        x? z = new x();
        Console.WriteLine(t.Name + (z is x));
    }
}
