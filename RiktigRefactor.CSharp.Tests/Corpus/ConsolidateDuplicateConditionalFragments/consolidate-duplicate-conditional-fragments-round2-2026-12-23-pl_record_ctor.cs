// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    record R(int A) { public R(bool c) : this(1)
    {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                A = 2;
            }
            else
            {
                Console.WriteLine("f");
                A = 2;
            }
    } }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            Console.WriteLine(new R(c));
        }
    }
}
