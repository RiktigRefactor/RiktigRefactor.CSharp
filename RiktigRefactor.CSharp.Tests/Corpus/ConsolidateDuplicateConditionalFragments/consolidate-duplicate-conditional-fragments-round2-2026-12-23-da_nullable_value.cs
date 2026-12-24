// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{

    static void Run(bool c)
    {
        int? v = c ? 3 : null;
        /*@a*/if (v.HasValue)
        {
            Console.WriteLine("has");
            Console.WriteLine(v.GetValueOrDefault() + (v ?? 7));
        }
        else
        {
            Console.WriteLine("none");
            Console.WriteLine(v.GetValueOrDefault() + (v ?? 7));
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
