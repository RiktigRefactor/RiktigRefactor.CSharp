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
        var c = new Cx();
        /*@a*/if (c[i] && c[i + 1] && c.Count > 1) S(c.Count);
    }
    class Cx { public int Count; public bool this[int k] { get { Count++; Console.Write("i" + k); return k % 2 == 0 || Count > 1; } } }
    static void Z()
    {
    }
}
