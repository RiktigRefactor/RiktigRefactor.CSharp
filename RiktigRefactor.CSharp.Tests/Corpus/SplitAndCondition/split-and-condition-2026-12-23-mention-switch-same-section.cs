// ATTACK a -
using System;
class P
{
    static int x = 100;
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        switch (Environment.ProcessorCount > 0 ? 0 : 1)
        {
            case 0:
                /*@a*/if (T("a") && F(out var x))
                    Console.WriteLine("body " + x);
                x = 3;
                Console.WriteLine(x);
                break;
        }
        Console.WriteLine(P.x);
    }
}
