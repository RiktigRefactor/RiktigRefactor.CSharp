// ATTACK a -
using System;
using static E;
enum E { A, B }
class P
{
    const E B = E.A;
    static void T(E v)
    {
        /*@a*/if (v == A) { Console.WriteLine("first"); }
        if (v == B) { Console.WriteLine("second"); }
    }
    static void Main() { T(E.A); T(E.B); }
}
