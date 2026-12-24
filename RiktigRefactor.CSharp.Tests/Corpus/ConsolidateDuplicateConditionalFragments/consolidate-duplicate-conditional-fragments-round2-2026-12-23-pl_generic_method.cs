// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    static void M<T>(bool c, T t) where T : struct
    {
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                Console.WriteLine(default(T).Equals(t) + typeof(T).Name);
            }
            else
            {
                Console.WriteLine("f");
                Console.WriteLine(default(T).Equals(t) + typeof(T).Name);
            }
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            M(c, 5);
        }
    }
}
