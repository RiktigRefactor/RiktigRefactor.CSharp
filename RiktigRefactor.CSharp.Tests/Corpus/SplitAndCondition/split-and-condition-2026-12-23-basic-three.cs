// ATTACK a -
using System;
class P
{
    static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    static void Main()
    {
        foreach (var m in new[] { 0, 1, 2, 3, 4, 5, 6, 7 })
        {
            /*@a*/if (T("a", (m & 1) != 0) && T("b", (m & 2) != 0) && T("c", (m & 4) != 0))
            {
                Console.WriteLine("body " + m);
            }
            Console.WriteLine("after " + m);
        }
    }
}
