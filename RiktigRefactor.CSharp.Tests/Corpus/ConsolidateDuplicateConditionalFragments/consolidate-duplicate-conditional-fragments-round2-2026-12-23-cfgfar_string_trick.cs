// ATTACK a -
using System;
static class U { public static void S(int n) => Console.WriteLine("S" + n); }
#if NOPE
class P { static void Run(bool q) { int n = 0; if (q) { U.S(n); } else { _ = @"
#endif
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
            _ = ""; n--;
            U.S(n);
        }
        Console.WriteLine(n);
    }
    static void Main() { Run(true); Run(false); }
}
