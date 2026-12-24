// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    static IEnumerable<int> M(bool c)
    {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                yield return 7;
            }
            else
            {
                Console.WriteLine("f");
                yield return 7;
            }
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            foreach (var v in M(c)) Console.WriteLine(v);
        }
    }
}
