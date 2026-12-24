// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    interface I { void M(bool c)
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
    } }
    class Im : I { }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            ((I)new Im()).M(c);
        }
    }
}
