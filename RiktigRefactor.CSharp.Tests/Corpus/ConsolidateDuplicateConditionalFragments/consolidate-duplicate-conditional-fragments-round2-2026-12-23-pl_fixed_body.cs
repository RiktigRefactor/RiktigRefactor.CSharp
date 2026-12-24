// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    static int[] arr = new int[1];
    static unsafe void M(bool c)
    {
        fixed (int* p = arr)
        {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                *p += 1;
            }
            else
            {
                Console.WriteLine("f");
                *p += 1;
            }
        }
        Console.WriteLine(arr[0]);
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            M(c);
        }
    }
}
