// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Bf { public int[] A = new int[3]; }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(new Bf { A = { [^1] = n } }.A[2]);
        }
        else
        {
            n--;
            Console.WriteLine(new Bf { A = { [^1] = n } }.A[2]);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
