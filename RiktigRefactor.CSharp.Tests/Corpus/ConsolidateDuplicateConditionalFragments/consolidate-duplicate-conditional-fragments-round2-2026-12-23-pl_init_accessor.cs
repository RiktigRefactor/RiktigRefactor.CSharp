// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    int Prop { get; init
    {
            bool c = value > 0;
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                field = value + 1;
            }
            else
            {
                Console.WriteLine("f");
                field = value + 1;
            }
    } }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            Console.WriteLine(new P { Prop = c ? 1 : 0 }.Prop);
        }
    }
}
