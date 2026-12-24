// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n++;
            { int q = n; n += q; }
        }
        else
        {
            n--;
            { int q = n; n += q; }
        }
        
        { int q = 5; Console.WriteLine(n + q); }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
