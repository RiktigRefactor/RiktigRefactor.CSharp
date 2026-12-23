// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
using System;
enum E : byte { Z, A, B, A2 = unchecked((byte)257), Max = 255, Max2 = byte.MaxValue }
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
        /*@p1*/if (v == E.A)
        {
            Console.WriteLine("M1 first");
        }
        if (v == E.A2)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(E v)
    {
        /*@p2*/if (v == E.Max)
        {
            Console.WriteLine("M2 first");
        }
        if (v == E.Max2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(E v)
    {
        /*@p3*/if (v == E.A)
        {
            Console.WriteLine("M3 first");
        }
        if (v == E.Max)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void Main()
    {
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max }) M0(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max }) M1(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max }) M2(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.Max }) M3(x);
    }
}
