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
        int n = int.MaxValue;
        try { checked
        {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                n += 1;
            }
            else
            {
                Console.WriteLine("f");
                n += 1;
            }
        } } catch (OverflowException) { Console.WriteLine("ovf"); }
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
