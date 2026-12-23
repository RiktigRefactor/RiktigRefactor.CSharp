// ATTACK a -
#define FOO
#undef BAR
using System;
class P
{
    static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            /*@a*/if (T("a", m % 2 == 0) && T("b", m > 1))
                Console.WriteLine("s");
#if BAR
            else Console.WriteLine("t");
#endif
        }
    }
}
