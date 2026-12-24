// ATTACK a -
using System;
class P { static void Main() { Other.N(true); Other.N(false); } }
//// FILE Other.AssemblyInfo.cs
using System;
public static class Other { public static void N(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine("S" + n);
        }
        else
        {
            n--;
            Console.WriteLine("S" + n);
        }
    } }
