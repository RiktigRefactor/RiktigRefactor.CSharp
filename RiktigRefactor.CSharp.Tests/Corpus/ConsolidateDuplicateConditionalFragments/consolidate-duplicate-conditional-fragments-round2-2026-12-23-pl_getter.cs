// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    bool c; int Prop { get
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
            return 1;
    } }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            Console.WriteLine(new P { c = c }.Prop);
        }
    }
}
