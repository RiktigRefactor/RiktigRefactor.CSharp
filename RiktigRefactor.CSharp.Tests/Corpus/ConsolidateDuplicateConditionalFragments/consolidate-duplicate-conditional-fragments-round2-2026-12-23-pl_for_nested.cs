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
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                Console.WriteLine(i + j);
            }
            else
            {
                Console.WriteLine("f");
                Console.WriteLine(i + j);
            }
            }
        }
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            M(c);
        }
    }
}
