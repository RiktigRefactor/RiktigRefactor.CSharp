// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int[] arr = { 1, 2, 3 };
    static void Run(bool c)
    {
        int n = 3;
        /*@a*/if (c)
        {
            n++;
            unsafe { fixed (int* p = arr) { p[0] += n; } }
        }
        else
        {
            n--;
            unsafe { fixed (int* p = arr) { p[0] += n; } }
        }
        Console.WriteLine(arr[0]);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
