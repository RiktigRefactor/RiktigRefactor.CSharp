// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static void Run(bool a, bool b)
    {
        if (a)
            if (b)
            {
                Console.WriteLine("b");
            }
            else
            {
                Console.WriteLine("!b");
            }
        /*@a*/Console.WriteLine("S1");
        while (a)
            if (b)
            {
                Console.WriteLine("b"); a = false;
            }
            else
            {
                Console.WriteLine("!b"); a = false;
            }
        /*@b*/Console.WriteLine("S2");
        lock (typeof(P))
            if (b)
            {
                Console.WriteLine("b");
            }
            else
            {
                Console.WriteLine("!b");
            }
        /*@c*/Console.WriteLine("S3");
    }
    static void Main() { Run(true, true); Run(true, false); Run(false, true); Run(false, false); }
}
