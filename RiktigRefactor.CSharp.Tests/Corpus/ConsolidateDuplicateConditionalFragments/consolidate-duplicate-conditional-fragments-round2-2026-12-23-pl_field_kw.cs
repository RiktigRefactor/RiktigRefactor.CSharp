// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    int Prop { get => field; set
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
            var p = new P(); p.Prop = c ? 1 : 0; Console.WriteLine(p.Prop);
        }
    }
}
