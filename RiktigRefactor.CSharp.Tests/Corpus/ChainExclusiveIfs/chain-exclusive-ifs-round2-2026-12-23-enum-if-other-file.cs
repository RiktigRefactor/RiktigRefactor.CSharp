// ATTACK a -
using System;
class P
{
    static void T(E v)
    {
        /*@a*/if (v == E.A) { Console.WriteLine("first"); }
        if (v == E.B) { Console.WriteLine("second"); }
    }
    static void Main() { T(E.A); T(E.B); }
}
//// FILE E.cs
enum E
{
    A = 1,
#if FOO
    B = 1,
#else
    B = 2,
#endif
}
