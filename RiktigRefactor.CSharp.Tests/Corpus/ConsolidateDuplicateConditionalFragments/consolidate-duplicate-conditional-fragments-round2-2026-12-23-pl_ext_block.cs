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
            c.M();
        }
    }
}
public static class Ext { extension(bool c) { public void M()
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
    } } }
