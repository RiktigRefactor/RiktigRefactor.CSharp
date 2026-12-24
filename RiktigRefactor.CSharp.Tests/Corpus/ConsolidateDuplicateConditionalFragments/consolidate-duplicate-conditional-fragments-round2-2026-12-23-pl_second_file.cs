// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{

    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            Other.N(c);
        }
    }
}
//// FILE Other.cs
using System;
public static class Other { public static void N(bool c)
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
