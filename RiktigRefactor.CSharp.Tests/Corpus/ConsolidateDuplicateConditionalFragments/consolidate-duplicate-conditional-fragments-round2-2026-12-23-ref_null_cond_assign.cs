// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Bx { public int V; }
    static void Run(bool c)
    {
        int n = 0;
        Bx? bx = c ? new Bx() : null;
        
        /*@a*/if (c)
        {
            n++;
            bx?.V = F(n);
        }
        else
        {
            n--;
            bx?.V = F(n);
        }
        
        Console.WriteLine(bx?.V);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
