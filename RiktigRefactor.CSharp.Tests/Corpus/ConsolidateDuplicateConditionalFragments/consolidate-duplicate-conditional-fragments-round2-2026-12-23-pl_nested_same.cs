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
            if (c)
            {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                Console.WriteLine("S" + c);
            }
            else
            {
                Console.WriteLine("f");
                Console.WriteLine("S" + c);
            }
            }
            else
            {
                if (c)
                {
                    Console.WriteLine("t");
                    Console.WriteLine("S" + c);
                }
                else
                {
                    Console.WriteLine("f");
                    Console.WriteLine("S" + c);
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
