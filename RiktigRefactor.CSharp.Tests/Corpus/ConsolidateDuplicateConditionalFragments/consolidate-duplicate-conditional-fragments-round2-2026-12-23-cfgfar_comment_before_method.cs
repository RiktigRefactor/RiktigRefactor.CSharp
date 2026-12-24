// ATTACK a -
using System;
class P
{
    static void S(int n) => Console.WriteLine("S" + n);
#if NOPE
    static void Run(bool q) { int n = 0; if (q) { S(n); } else { /*
#endif
    static void Run(bool c)
    {
        int n = 0;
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
