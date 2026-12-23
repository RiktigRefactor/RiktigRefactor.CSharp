// ATTACK a -
// ATTACK b -
using System;
class P
{
    static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    static bool X(string s) { Console.WriteLine(s); throw new InvalidOperationException(s); }
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            try
            {
                /*@a*/if (T("a", m % 2 == 0) && X("x" + m) && T("c", true))
                    Console.WriteLine("body");
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
            string? s = m > 1 ? null : "abc";
            try
            {
                /*@b*/if ((s ?? throw new ArgumentException("null s")).Length == 3 && s[m] == 'a')
                    Console.WriteLine("body2");
            }
            catch (Exception e) { Console.WriteLine(e.GetType().Name + e.Message); }
        }
    }
}
