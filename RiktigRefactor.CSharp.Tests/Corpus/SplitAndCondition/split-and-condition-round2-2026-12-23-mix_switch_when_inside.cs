// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

class P
{
    static int n;
    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return n++ % 2 == 0; }
    static bool C() { Console.Write("C"); return n % 3 != 0; }
    static void S(object? k = null) => Console.WriteLine("S" + k);

    static void Main()
    {
        for (int i = 0; i < 4; i++) { Run(i); Console.WriteLine(); }
    }
    static void Run(int i)
    {
        switch (i)
        {
            case var z when z > 0 && B():
                /*@a*/if (A() && z is > 1 and var w && w < 9) S(w);
                break;
            default:
                /*@b*/if (A() && i is 0) goto case 77;
                break;
            case 77:
                S(77);
                break;
        }
    }
}
