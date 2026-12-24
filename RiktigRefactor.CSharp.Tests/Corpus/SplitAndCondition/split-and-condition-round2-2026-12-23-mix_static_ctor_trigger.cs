// ATTACK a -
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
        /*@a*/if (A() && i > 1 && Lazy1.V > 0) S(Lazy1.V);
    }
    class Lazy1 { public static int V = Init(); static int Init() { Console.Write("init"); return 3; } }
    static void Z()
    {
    }
}
