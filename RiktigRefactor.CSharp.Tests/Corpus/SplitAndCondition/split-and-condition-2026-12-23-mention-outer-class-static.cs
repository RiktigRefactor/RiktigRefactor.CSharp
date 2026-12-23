// ATTACK a -
using System;
class O
{
    public static int x = 1;
    public class P
    {
        static bool T(string s) { Console.WriteLine(s); return true; }
        static bool F(out int v) { v = 7; return true; }
        public static void Run()
        {
            /*@a*/if (T("a") && F(out var x))
                Console.WriteLine("body " + x);
            x = 10;
            Console.WriteLine(x);
        }
    }
    static void Main() { P.Run(); Console.WriteLine(x); }
}
