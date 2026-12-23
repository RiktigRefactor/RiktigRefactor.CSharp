// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
// ATTACK p4 -
// ATTACK p5 -
// ATTACK p6 -
// ATTACK p7 -
// ATTACK p8 -
// ATTACK p9 -
using System;
enum E { Z, A, A2 = A, B }
class P
{
    static void M0(E? v)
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
    static void M1(E? v)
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
    static void M2(E? v)
    {
        /*@p2*/if (v == null)
        {
            Console.WriteLine("M2 first");
        }
        if (v == default)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(E? v)
    {
        /*@p3*/if (v == E.Z)
        {
            Console.WriteLine("M3 first");
        }
        if (v == default)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(E? v)
    {
        /*@p4*/if (v == E.Z)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 0)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(E? v)
    {
        /*@p5*/if (v == null)
        {
            Console.WriteLine("M5 first");
        }
        if (v == E.Z)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(E? v)
    {
        /*@p6*/if (v == E.A)
        {
            Console.WriteLine("M6 first");
        }
        if (v == null)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(E? v)
    {
        /*@p7*/if (v == E.Z)
        {
            Console.WriteLine("M7 first");
        }
        if (v == default(E))
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(E? v)
    {
        /*@p8*/if (v == null)
        {
            Console.WriteLine("M8 first");
        }
        if (v == default(E?))
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(E? v)
    {
        /*@p9*/if (v == E.A)
        {
            Console.WriteLine("M9 first");
        }
        if (v == (E?)E.A2)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void Main()
    {
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M0(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M1(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M2(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M3(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M4(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M5(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M6(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M7(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M8(x);
        foreach (var x in new E?[] { E.Z, E.A, E.B, null }) M9(x);
    }
}
