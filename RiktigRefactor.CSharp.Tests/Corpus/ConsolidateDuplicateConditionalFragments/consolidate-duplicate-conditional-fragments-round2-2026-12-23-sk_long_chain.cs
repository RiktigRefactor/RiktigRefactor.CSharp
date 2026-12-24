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
            Console.WriteLine(new[] { 3, 1, 2 }.OrderBy(F).First());
        }
        else
        {
            n--;
            Console.WriteLine(new[] { 3, 1, 2 }.OrderBy(F).First());
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
