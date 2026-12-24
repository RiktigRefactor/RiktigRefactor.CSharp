// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static unsafe void Run(bool c)
    {
        int n = 0;
        nint fp = (nint)(delegate*<int, int>)&F;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine((nint)(delegate*<int, int>)&F == fp);
        }
        else
        {
            n--;
            Console.WriteLine((nint)(delegate*<int, int>)&F == fp);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
