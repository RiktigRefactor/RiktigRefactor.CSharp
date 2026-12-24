// ATTACK a -
using System;
class P
{
    static void S(int n) => Console.WriteLine("S" + n);
    static void Run(bool c)
    {
        int n = 0; bool q = c;
#if NOPE
        if (q) { S(n); } else { /*
#endif
        Console.WriteLine("start");
        for (int i = 0; i < 2; i++)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine("mid");
        /*@a*/if (c)
        {
            n++;
            S(n);
        }
        else
        {   /* k */
            n--;
            S(n);
        }
        Console.WriteLine(n);
    }
    static void Main() { Run(true); Run(false); }
}
