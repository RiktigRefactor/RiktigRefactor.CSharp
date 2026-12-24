// ATTACK a -
// ATTACK b -
using System;
using X = E;
using static E;
enum E { A, B, C = A }
class P
{
    static void T(E v)
    {
        /*@a*/if (v == X.A) { Console.WriteLine("first"); }
        if (v == C) { Console.WriteLine("second"); }
        /*@b*/if (v == A) { Console.WriteLine("first"); }
        if (v == B) { Console.WriteLine("second"); }
    }
    static void Main() { T(E.A); T(E.B); }
}
