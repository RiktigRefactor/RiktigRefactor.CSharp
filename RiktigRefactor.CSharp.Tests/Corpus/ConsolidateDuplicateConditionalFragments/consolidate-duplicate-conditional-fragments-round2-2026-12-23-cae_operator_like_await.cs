// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class Aw { public string E; public Aw(int v, [CallerArgumentExpression("v")] string e = "") { E = e; } public System.Runtime.CompilerServices.TaskAwaiter<string> GetAwaiter() => Task.FromResult(E).GetAwaiter(); }
    static async Task RunA(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(await new Aw(n +
                1));
        }
        else
        {
            n--;
            Console.WriteLine(await new Aw(n +
                1));
        }
    }
    static void Main()
    {
        RunA(true).Wait(); RunA(false).Wait();
    }
}
