// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static int[] arr = new int[2];
    static ref int Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n = 1;
            return ref arr[F(n) & 1];
        }
        else
        {
            n = 2;
            return ref arr[F(n) & 1];
        }
        
        throw new Exception();
    }
    static void Main()
    {
        Run(true) = 5; Run(false) = 6; Console.WriteLine(arr[0] + " " + arr[1]);
    }
}
