// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    class Q { public static bool c = Environment.TickCount64 > 0; static Q()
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
    } public static void T() { } }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            Q.T();
        }
    }
}
