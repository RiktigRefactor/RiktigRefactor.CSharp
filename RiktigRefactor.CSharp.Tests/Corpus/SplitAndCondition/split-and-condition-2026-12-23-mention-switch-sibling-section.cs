// ATTACK a -
using System;
class P
{
    static int x = 100;
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        for (var k = 0; k < 3; k++)
        {
            switch (k)
            {
                case 0:
                    /*@a*/if (T("a") && F(out var x))
                        Console.WriteLine("body " + x);
                    break;
                case 1:
                    x = 3;
                    Console.WriteLine(x);
                    break;
                default:
                    Console.WriteLine(P.x);
                    break;
            }
        }
    }
}
