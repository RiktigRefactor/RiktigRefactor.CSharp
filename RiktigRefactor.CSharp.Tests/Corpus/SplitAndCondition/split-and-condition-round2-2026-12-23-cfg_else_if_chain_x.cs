// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static void Run(Action a, [System.Runtime.CompilerServices.CallerArgumentExpression("a")] string e = "") { Console.WriteLine(e.Length); a(); }
    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return false; }
    static bool Pp() { Console.Write("p"); return true; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void T() => Console.WriteLine("T");
    static void Main()
    {
        if (!Pp()) S(1);
        else /*@a*/if (A() && B()) S();
#if X
        else T();
#endif
        Console.WriteLine(P.t);
    }
}
