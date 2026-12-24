// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static volatile int vf;
    static void Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n++;
            vf = vf + F(n);
        }
        else
        {
            n--;
            vf = vf + F(n);
        }
        
        Console.WriteLine(vf);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
