// ATTACK a -
using System;
static class U { public static void S(int n) => Console.WriteLine("S" + n); }
class P
{
    static void Run(bool c)
    {
        int n = 0;
#if NOPE
        /*
#endif
        Console.WriteLine("pre"); /* x */
        /*@a*/if (c)
        {
            n++;
            U.S(n);
        }
        else
        {
            n--;
            U.S(n);
        }
        Console.WriteLine(n);
    }
    static void Main() { Run(true); Run(false); }
}
