// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static int Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n++;
            return F(n);
        }
        else
        {
            n--;
            return F(n);
        }
        
        return -1;
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
