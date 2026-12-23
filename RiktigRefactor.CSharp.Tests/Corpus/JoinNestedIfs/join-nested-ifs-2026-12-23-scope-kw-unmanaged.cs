// ATTACK a -
// ATTACK b -
using System;
using System.Linq;
class P
{
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
    static int Prop
    {
        get
        {
            /*@a*/if (Yes())
            {
                if (O() is int unmanaged)
                {
                    Console.WriteLine("in " + unmanaged);
                }
            }
            var r = nameof(P) + (O() is not string or null) + (from q in new[] { 1 } let w = q where w > 0 select w).Sum();
            Console.WriteLine(r);
            return 1;
        }
        set
        {
            /*@b*/if (Yes())
            {
                if (O() is int unmanaged)
                {
                    Console.WriteLine("in " + unmanaged);
                }
            }
            Console.WriteLine(value + nameof(Prop) + (O() is int and > 3));
        }
    }
    static void Main()
    {
        Prop = Prop + 1;
    }
}
