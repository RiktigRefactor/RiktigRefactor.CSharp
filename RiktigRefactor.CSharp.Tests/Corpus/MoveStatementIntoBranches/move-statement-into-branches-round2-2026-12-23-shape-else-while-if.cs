// ATTACK a -
// ATTACK b -
using System;
class P
{
    static void Run(bool a, bool b)
    {
        int k = 2;
        if (a)
        {
            Console.WriteLine("a");
        }
        else while (k-- > 0)
            if (b)
            {
                Console.WriteLine("b");
            }
            else
            {
                Console.WriteLine("!b");
            }
        /*@a*/Console.WriteLine("S1");
        if (a)
        {
            Console.WriteLine("a");
        }
        else
            if (b)
            {
                Console.WriteLine("b");
            }
            else
            {
                Console.WriteLine("!b");
            }
        /*@b*/Console.WriteLine("S2");
    }
    static void Main() { Run(true, true); Run(false, false); Run(false, true); }
}
