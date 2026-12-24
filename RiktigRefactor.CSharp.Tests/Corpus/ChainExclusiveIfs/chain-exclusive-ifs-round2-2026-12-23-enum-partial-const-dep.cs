// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
enum E { A = K.X, B = K.Y, C = sizeof(long), D = 8, G = K.L, H = 1 }
class K { public const int X = 1; public const int Y = X + 0; public const string S = "a"; public const int L = 1; }
class P
{
    static void T(E v)
    {
        /*@a*/if (v == E.A) { Console.WriteLine("first"); }
        if (v == E.B) { Console.WriteLine("second"); }
        /*@b*/if (v == E.C) { Console.WriteLine("c"); }
        if (v == E.D) { Console.WriteLine("d"); }
        /*@c*/if (v == E.G) { Console.WriteLine("g"); }
        if (v == E.H) { Console.WriteLine("h"); }
    }
    static void Main() { T(E.A); T(E.C); }
}
