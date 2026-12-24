// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class D : IDisposable { public void Dispose() => Console.WriteLine("D"); }
class P
{
    static int n;
    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return n++ % 2 == 0; }
    static bool C() { Console.Write("C"); return true; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void Main()
    {
        for (int i = 0; i < 3; i++) { Run(i); }
    }
    static void Run(int i)
    {
        Console.WriteLine($"""
            a{((Func<int>)(() =>
            {
                /*@a*/if (A() && B())
                    return 1;
                return 0;
            }))()}
            b
            """);
    }
}
