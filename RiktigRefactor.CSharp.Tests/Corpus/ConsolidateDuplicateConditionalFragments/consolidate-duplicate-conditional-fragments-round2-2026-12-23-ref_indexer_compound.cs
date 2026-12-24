// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Ix { int[] a = new int[4]; public int this[int i] { get { Console.WriteLine("g" + i); return a[i]; } set { Console.WriteLine("s" + i + value); a[i] = value; } } }
    static Ix ix = new();
    static void Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n++;
            ix[F(1)] += F(2);
        }
        else
        {
            n--;
            ix[F(1)] += F(2);
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
