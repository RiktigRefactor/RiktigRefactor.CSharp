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
            n += new List<int> { F(1), F(2) }.Count;
        }
        else
        {
            n--;
            n += new List<int> { F(1), F(2) }.Count;
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
