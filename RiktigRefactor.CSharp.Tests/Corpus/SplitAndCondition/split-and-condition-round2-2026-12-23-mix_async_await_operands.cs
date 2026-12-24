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
        RunA(i).Wait();
    }
    static async Task<bool> AA(bool v) { await Task.Yield(); Console.Write("a"); return v; }
    static async Task RunA(int i)
    {
        /*@a*/if (await AA(i > 0) && await AA(i > 1) && await AA(i > 2))
        {
            await Task.Yield();
            S(i);
        }
    }
}
