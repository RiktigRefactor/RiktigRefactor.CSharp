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
// ATTACK p10 -
// ATTACK p11 -
// ATTACK p12 -
// ATTACK p13 -
// ATTACK p14 -
// ATTACK p15 -
// ATTACK p16 -
// ATTACK p17 -
// ATTACK p18 -
// ATTACK p19 -
// ATTACK p20 -
// ATTACK p21 -
// ATTACK p22 -
using System;
using Al = E;
using static E;
enum E { Z, A, A2 = A, B, C = A | B, Neg = -1, Neg2 = ~0 }
namespace N { enum F { X = 1 } }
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
        /*@p2*/if (v == E.A)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 0)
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
        /*@p4*/if (v == E.Z)
        {
            Console.WriteLine("M4 first");
        }
        if (v == default)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(E v)
    {
        /*@p5*/if (v == E.A)
        {
            Console.WriteLine("M5 first");
        }
        if (v == (E)1)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(E v)
    {
        /*@p6*/if (v == E.Z)
        {
            Console.WriteLine("M6 first");
        }
        if (v == 0L)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(E v)
    {
        /*@p7*/if (v == E.Z)
        {
            Console.WriteLine("M7 first");
        }
        if (v == -0)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(E v)
    {
        /*@p8*/if (v == E.A)
        {
            Console.WriteLine("M8 first");
        }
        if (v == (E.A | E.Z))
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(E v)
    {
        /*@p9*/if (v == E.B)
        {
            Console.WriteLine("M9 first");
        }
        if (v == E.C)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(E v)
    {
        /*@p10*/if (v == E.C)
        {
            Console.WriteLine("M10 first");
        }
        if (v == (E.A | E.B))
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(E v)
    {
        /*@p11*/if (v == E.A2)
        {
            Console.WriteLine("M11 first");
        }
        if (v == E.B)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(E v)
    {
        /*@p12*/if (v == E.Z)
        {
            Console.WriteLine("M12 first");
        }
        if (v == 0x0)
        {
            Console.WriteLine("M12 second");
        }
    }
    static void M13(E v)
    {
        /*@p13*/if (v == E.Z)
        {
            Console.WriteLine("M13 first");
        }
        if (v == default(E))
        {
            Console.WriteLine("M13 second");
        }
    }
    static void M14(E v)
    {
        /*@p14*/if (v == E.A)
        {
            Console.WriteLine("M14 first");
        }
        if (v == global::E.A2)
        {
            Console.WriteLine("M14 second");
        }
    }
    static void M15(E v)
    {
        /*@p15*/if (v == E.A)
        {
            Console.WriteLine("M15 first");
        }
        if (v == Al.A2)
        {
            Console.WriteLine("M15 second");
        }
    }
    static void M16(E v)
    {
        /*@p16*/if (v == E.B)
        {
            Console.WriteLine("M16 first");
        }
        if (v == Al.A2)
        {
            Console.WriteLine("M16 second");
        }
    }
    static void M17(E v)
    {
        /*@p17*/if (v == A)
        {
            Console.WriteLine("M17 first");
        }
        if (v == A2)
        {
            Console.WriteLine("M17 second");
        }
    }
    static void M18(E v)
    {
        /*@p18*/if (v == A)
        {
            Console.WriteLine("M18 first");
        }
        if (v == B)
        {
            Console.WriteLine("M18 second");
        }
    }
    static void M19(E v)
    {
        /*@p19*/if (v == E.Neg)
        {
            Console.WriteLine("M19 first");
        }
        if (v == E.Neg2)
        {
            Console.WriteLine("M19 second");
        }
    }
    static void M20(E v)
    {
        /*@p20*/if (v == E.Z)
        {
            Console.WriteLine("M20 first");
        }
        if (v == 0u)
        {
            Console.WriteLine("M20 second");
        }
    }
    static void M21(E v)
    {
        /*@p21*/if (v == E.Z)
        {
            Console.WriteLine("M21 first");
        }
        if (v == (0))
        {
            Console.WriteLine("M21 second");
        }
    }
    static void M22(E v)
    {
        /*@p22*/if (v == E.Z)
        {
            Console.WriteLine("M22 first");
        }
        if (v == new E())
        {
            Console.WriteLine("M22 second");
        }
    }
    static void Main()
    {
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M0(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M1(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M2(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M3(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M4(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M5(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M6(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M7(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M8(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M9(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M10(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M11(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M12(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M13(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M14(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M15(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M16(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M17(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M18(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M19(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M20(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M21(x);
        foreach (var x in new E[] { E.Z, E.A, E.B, E.C, E.Neg, (E)77 }) M22(x);
    }
}
