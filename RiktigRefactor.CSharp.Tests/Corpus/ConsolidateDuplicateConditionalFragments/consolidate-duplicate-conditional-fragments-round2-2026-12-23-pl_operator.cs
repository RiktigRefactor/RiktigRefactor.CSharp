// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    public static P operator +(P a, bool c)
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
            return a;
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            _ = new P() + c;
        }
    }
}
