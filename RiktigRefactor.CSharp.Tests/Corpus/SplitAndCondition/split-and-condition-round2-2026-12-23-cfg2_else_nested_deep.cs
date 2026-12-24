// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;

    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return false; }
    static bool Pp() { Console.Write("p"); return true; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void T() => Console.WriteLine("T");
    static void Main()
    {
        /*@a*/if (A() && B()) S();
#if X1
#if X2
#if X3
#if X4
#if X5
#if X6
#if X7
#if X8
        else T();
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
        Console.WriteLine(P.t);
    }
}
