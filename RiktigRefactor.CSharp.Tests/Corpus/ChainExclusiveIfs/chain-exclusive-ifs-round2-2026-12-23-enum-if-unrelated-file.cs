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
enum E { A = K.X, B = 2 }
//// FILE K.cs
class K
{
#if FOO
    public const int X = 2;
#else
    public const int X = 1;
#endif
}
