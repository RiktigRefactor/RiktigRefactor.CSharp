// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    interface I<T> where T : I<T> { static virtual void M(bool c)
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
    class Im : I<Im> { }
    static void Call<T>(bool c) where T : I<T> => T.M(c);
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            Call<Im>(c);
        }
    }
}
