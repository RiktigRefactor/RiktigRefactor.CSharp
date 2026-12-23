// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
using System;
enum E : long { A = 1, B = 2, Min = long.MinValue, Min2 = -9223372036854775808, A2 = B - A }
class P
{
    static void M0(E v)
    {
        /*@p0*/if (v == E.A)
        {
            Console.WriteLine("M0 first");
        }
        if (v == E.B)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(E v)
    {
        /*@p1*/if (v == E.Min)
        {
            Console.WriteLine("M1 first");
        }
        if (v == E.Min2)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(E v)
    {
        /*@p2*/if (v == E.A)
        {
            Console.WriteLine("M2 first");
        }
        if (v == E.A2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void Main()
    {
        foreach (var x in new E[] { E.A, E.B, E.Min }) M0(x);
        foreach (var x in new E[] { E.A, E.B, E.Min }) M1(x);
        foreach (var x in new E[] { E.A, E.B, E.Min }) M2(x);
    }
}
