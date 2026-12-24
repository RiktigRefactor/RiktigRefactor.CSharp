// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    event Action E { add
    {
            bool c = value != null && value.Method.Name.Contains("T");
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
    } remove { } }
    static void T() { }
    static void U() { }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            if (c) new P().E += T; else new P().E += U;
        }
    }
}
