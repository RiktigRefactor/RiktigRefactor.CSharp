// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Ex(int v) => Console.WriteLine("m" + v);
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            Action<int> Ex = v => Console.WriteLine("l" + v); n++;
            Ex(n);
        }
        else
        {
            n--;
            Ex(n);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
