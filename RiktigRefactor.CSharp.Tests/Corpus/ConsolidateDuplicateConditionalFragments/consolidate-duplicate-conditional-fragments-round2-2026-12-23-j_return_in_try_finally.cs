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
        
        try {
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
        } finally { Console.WriteLine("fin" + n); }
        
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
