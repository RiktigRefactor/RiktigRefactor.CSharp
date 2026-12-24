// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        for (int k = 1; k <= 2; k++)
        switch (k)
        {
            case 1:
                /*@a*/if (A() && o is int t) Console.WriteLine(t);
                break;
            case int z when (\u0074 = z + 20) > 0:
                Console.WriteLine(z);
                break;
        }
        Console.WriteLine(P.t);
    }
}
