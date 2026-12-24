// ATTACK a -
using System;
using System.Runtime.CompilerServices;
class P
{
    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return false; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void Run(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine(e.Length); a(); }

#if X
    static void Main() { Run(() =>
#else
    static void Main()
#endif
    {
        S(1);
        {
            S(2);
            /*@a*/if (A() && B()) S();
        }
        S(3);
    }
#if X
    ); }
#endif
}
