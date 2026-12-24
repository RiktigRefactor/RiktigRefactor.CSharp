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
        foreach (var q in It(i)) S(q);
    }
    static IEnumerable<int> It(int i)
    {
        /*@a*/if (A() && B() && i is var k)
        {
            yield return k;
            yield return k + 10;
        }
        /*@b*/if (C() && i > 1) yield break;
        yield return 99;
    }
}
