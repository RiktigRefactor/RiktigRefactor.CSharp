// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    class Pc(int a) { public void M(bool c)
    {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                a++;
            }
            else
            {
                Console.WriteLine("f");
                a++;
            }
    } public int A => a; }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            var p = new Pc(1); p.M(c); Console.WriteLine(p.A);
        }
    }
}
