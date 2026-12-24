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
            { ref readonly int r = ref n; Console.WriteLine(r); }
        }
        else
        {
            n--;
            { ref readonly int r = ref n; Console.WriteLine(r); }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
