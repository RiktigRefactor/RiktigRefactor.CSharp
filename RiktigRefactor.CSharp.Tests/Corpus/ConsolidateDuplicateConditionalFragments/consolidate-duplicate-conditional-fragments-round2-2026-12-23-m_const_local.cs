// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    const long K = 5;
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            const int K = 1;
            Console.WriteLine(K + 1);
        }
        else
        {
            n--;
            Console.WriteLine(K + 1);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
