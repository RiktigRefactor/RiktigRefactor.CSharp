// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    static unsafe void M(bool c)
    {
        int n = 0; int* p = &n;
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
        Console.WriteLine(n);
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            M(c);
        }
    }
}
