// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    static void M(bool c)
    {
        int i = 0;
        do
        {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                i++;
            }
            else
            {
                Console.WriteLine("f");
                i++;
            }
        } while (i < 2);
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            M(c);
        }
    }
}
