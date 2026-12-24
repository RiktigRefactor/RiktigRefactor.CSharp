// ATTACK a -
using System;
static class U { public static void S(int n) => Console.WriteLine("S" + n); }
#if NOPE
class P { static void Run(bool q) { int n = 0; if (q) { U.S(n); } else { /*
#endif
class Mid { int x = 1; int Get() => x; }
class P
{
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            U.S(n);
        }
        else
        {
            /* k */
            n--;
            U.S(n);
        }
        Console.WriteLine(n);
    }
    static void Main() { Run(true); Run(false); }
}
