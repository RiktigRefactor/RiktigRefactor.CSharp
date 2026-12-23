// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static bool T(string n, bool v) { Console.Write(n + "=" + v + " "); return v; }
    static int x = 100;
    static void Show() { Console.WriteLine("field=" + P.x); }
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
        try { throw new Exception("e"); } catch (Exception x) { Console.WriteLine(x.Message); }
        Show();
    }
}
