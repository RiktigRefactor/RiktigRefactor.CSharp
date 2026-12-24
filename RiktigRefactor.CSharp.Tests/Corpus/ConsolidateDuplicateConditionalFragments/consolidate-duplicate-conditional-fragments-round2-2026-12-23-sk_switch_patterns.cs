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
            switch ((object)n)
            {
                case int q when q > 0: F(q); break;
                case int q: F(-q); break;
            }
        }
        else
        {
            n--;
            switch ((object)n)
            {
                case int q when q > 0: F(q); break;
                case int q: F(-q); break;
            }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
