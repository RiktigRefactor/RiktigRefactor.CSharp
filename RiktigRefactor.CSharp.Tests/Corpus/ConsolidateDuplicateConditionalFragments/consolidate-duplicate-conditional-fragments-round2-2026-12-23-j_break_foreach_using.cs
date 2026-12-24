// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Dz : IDisposable { public void Dispose() => Console.WriteLine("disp"); }
    static void Run(bool c)
    {
        int n = 0;
        
        foreach (var q in new[] { 1, 2 }) { using var d = new Dz();
        /*@a*/if (c)
        {
            n++;
            break;
        }
        else
        {
            n--;
            break;
        }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
