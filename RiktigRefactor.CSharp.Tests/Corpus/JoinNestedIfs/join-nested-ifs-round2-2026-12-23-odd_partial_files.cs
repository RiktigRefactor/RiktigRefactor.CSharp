// ATTACK a -
using System;
partial class P
{
    static int t = 100;
    static void Main()
    {
        bool p = true; object o = 3;
        /*@a*/if (p)
        {
            if (o is int t)
            {
                Console.WriteLine(t);
            }
        }
        Other();
    }
}
//// FILE Other.cs
using System;
partial class P
{
    static void Other() { t = 5; Console.WriteLine(t); }
}
