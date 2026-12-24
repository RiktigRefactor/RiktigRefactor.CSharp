// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    int v; int Prop { set
    {
            bool c = value > 0;
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                v = value;
            }
            else
            {
                Console.WriteLine("f");
                v = value;
            }
    } }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            new P().Prop = c ? 1 : 0;
        }
    }
}
