// ATTACK a -
using System;
using System.Runtime.CompilerServices;
class P
{
    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return false; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
#if X
    static void Run(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine(e.Length); a(); }
#else
    static void Run(Action a) { a(); }
#endif

    static void Main()
    {
        /*@a*/if (A() && !B())
        {
            Run(() =>
            {
                S();
            });
        }
    }
}
