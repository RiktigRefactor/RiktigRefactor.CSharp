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
        if (n == 0 && !c) goto M;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine("S" + n);
        }
        else
        {
            n--;
            Console.WriteLine("S" + n);
        }
        
        M:
        n += 3; Console.WriteLine("m" + n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
