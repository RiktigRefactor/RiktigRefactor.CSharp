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
        
        using (new Dz()) {
        /*@a*/if (c)
        {
            n++;
            return;
        }
        else
        {
            n--;
            return;
        }
        }
        
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
