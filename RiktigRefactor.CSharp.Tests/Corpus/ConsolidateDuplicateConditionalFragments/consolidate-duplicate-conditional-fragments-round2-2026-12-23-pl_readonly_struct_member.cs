// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    struct Sx { public int V; public readonly void M(bool c)
    {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                Console.WriteLine(V);
            }
            else
            {
                Console.WriteLine("f");
                Console.WriteLine(V);
            }
    } }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            var s = new Sx(); s.M(c);
        }
    }
}
