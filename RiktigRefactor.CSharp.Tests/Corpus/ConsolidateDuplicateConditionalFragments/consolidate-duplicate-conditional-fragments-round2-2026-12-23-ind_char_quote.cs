// ATTACK a -
using System;
class P
{
    static void S(int n) => Console.WriteLine("S" + n);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            S(n + '"'
+ 11 + @"q
  ""r".Length);
        }
        else
        {
            n--;
            S(n + '"'
+ 11 + @"q
  ""r".Length);
        }
        Console.WriteLine(n);
    }
    static void Main() { Run(true); Run(false); }
}
