// ATTACK a -
// ATTACK b -
using System;
class P
{
    static int tx = 100;
    static void Main()
    {
        object o = 3; bool a = true;
        {
            /*@a*/if (a)
            {
                if (o is int tx)
                {
                    Console.WriteLine(tx);
                }
            }
            t‍x = 5;
            Console.WriteLine(P.tx);
        }
        {
            /*@b*/if (a)
            {
                if (o is int t‍x)
                {
                    Console.WriteLine(t‍x);
                }
            }
            tx = 6;
            Console.WriteLine(P.tx);
        }
    }
}
