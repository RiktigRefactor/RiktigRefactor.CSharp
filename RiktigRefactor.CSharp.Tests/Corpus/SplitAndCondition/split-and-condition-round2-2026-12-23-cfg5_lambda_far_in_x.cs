// ATTACK a -
using System;
using System.Runtime.CompilerServices;
class P
{
    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return false; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void Run(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine(e.Length); a(); }

    static void Main()
    {
#if X
        Run(() => {
#endif
        S(1);
        S(2);
        {
            S(4);
            /*@a*/if (A() && B()) S();
            S(5);
        }
        S(3);
#if X
        });
#endif
    }
}
