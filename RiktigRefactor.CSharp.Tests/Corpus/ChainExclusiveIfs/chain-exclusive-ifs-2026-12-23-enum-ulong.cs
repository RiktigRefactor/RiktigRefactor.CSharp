// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
// ATTACK p4 -
using System;
enum E : ulong { Z, A, B, Max = ulong.MaxValue, Max2 = 18446744073709551615, Hi = 1UL << 63, Hi2 = 9223372036854775808 }
class P
{
    static void M0(E v)
    {
        /*@p0*/if (v == E.Max)
        {
            Console.WriteLine("M0 first");
        }
        if (v == E.Max2)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(E v)
    {
        /*@p1*/if (v == E.A)
        {
            Console.WriteLine("M1 first");
        }
        if (v == E.B)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(E v)
    {
        /*@p2*/if (v == E.Hi)
        {
            Console.WriteLine("M2 first");
        }
        if (v == E.Hi2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(E v)
    {
        /*@p3*/if (v == E.Z)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 0)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(E v)
    {
        /*@p4*/if (v == E.A)
        {
            Console.WriteLine("M4 first");
        }
        if (v == E.Max)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void Main()
    {
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max, E.Hi }) M0(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max, E.Hi }) M1(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max, E.Hi }) M2(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max, E.Hi }) M3(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max, E.Hi }) M4(x);
    }
}
