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
// ATTACK p23 -
// ATTACK p24 -
// ATTACK p25 -
// ATTACK p26 -
// ATTACK p27 -
// ATTACK p28 -
// ATTACK p29 -
// ATTACK p30 -
using System;
class P
{
    static void M0(int v)
    {
        /*@p0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(int v)
    {
        /*@p1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
        }
        if (v == 0x1)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(int v)
    {
        /*@p2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 0b1)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(int v)
    {
        /*@p3*/if (v == 1_0)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 10)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(int v)
    {
        /*@p4*/if (v == 0)
        {
            Console.WriteLine("M4 first");
        }
        if (v == -0)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(int v)
    {
        /*@p5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
        }
        if (v == +1)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(int v)
    {
        /*@p6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
        }
        if (v == (1))
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(int v)
    {
        /*@p7*/if (v == -1)
        {
            Console.WriteLine("M7 first");
        }
        if (v == - 1)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(int v)
    {
        /*@p8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
        }
        if (v == 1L)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(int v)
    {
        /*@p9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
        }
        if (v == 1u)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(int v)
    {
        /*@p10*/if (v == 1)
        {
            Console.WriteLine("M10 first");
        }
        if (v == 1.0)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(int v)
    {
        /*@p11*/if (v == 1)
        {
            Console.WriteLine("M11 first");
        }
        if (v == 1f)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(int v)
    {
        /*@p12*/if (v == 1)
        {
            Console.WriteLine("M12 first");
        }
        if (v == 1m)
        {
            Console.WriteLine("M12 second");
        }
    }
    static void M13(int v)
    {
        /*@p13*/if (v == 65)
        {
            Console.WriteLine("M13 first");
        }
        if (v == 'A')
        {
            Console.WriteLine("M13 second");
        }
    }
    static void M14(int v)
    {
        /*@p14*/if (v == 16777217)
        {
            Console.WriteLine("M14 first");
        }
        if (v == 16777216f)
        {
            Console.WriteLine("M14 second");
        }
    }
    static void M15(int v)
    {
        /*@p15*/if (v == 2147483647)
        {
            Console.WriteLine("M15 first");
        }
        if (v == 2147483648)
        {
            Console.WriteLine("M15 second");
        }
    }
    static void M16(int v)
    {
        /*@p16*/if (v == -1)
        {
            Console.WriteLine("M16 first");
        }
        if (v == 0xFFFFFFFF)
        {
            Console.WriteLine("M16 second");
        }
    }
    static void M17(int v)
    {
        /*@p17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
        }
        if (v == default)
        {
            Console.WriteLine("M17 second");
        }
    }
    static void M18(int v)
    {
        /*@p18*/if (v == 0)
        {
            Console.WriteLine("M18 first");
        }
        if (v == default)
        {
            Console.WriteLine("M18 second");
        }
    }
    static void M19(int v)
    {
        /*@p19*/if (v == 0)
        {
            Console.WriteLine("M19 first");
        }
        if (v == default(int))
        {
            Console.WriteLine("M19 second");
        }
    }
    static void M20(int v)
    {
        /*@p20*/if (v == -2147483648)
        {
            Console.WriteLine("M20 first");
        }
        if (v == 2147483648)
        {
            Console.WriteLine("M20 second");
        }
    }
    static void M21(int v)
    {
        /*@p21*/if (v == 1)
        {
            Console.WriteLine("M21 first");
        }
        if (v == -(-1))
        {
            Console.WriteLine("M21 second");
        }
    }
    static void M22(int v)
    {
        /*@p22*/if (v == 1)
        {
            Console.WriteLine("M22 first");
        }
        if (v == ~-2)
        {
            Console.WriteLine("M22 second");
        }
    }
    static void M23(int v)
    {
        /*@p23*/if (v == 2)
        {
            Console.WriteLine("M23 first");
        }
        if (v == 1+1)
        {
            Console.WriteLine("M23 second");
        }
    }
    static void M24(int v)
    {
        /*@p24*/if (v == 2147483647)
        {
            Console.WriteLine("M24 first");
        }
        if (v == 2147483647.0f)
        {
            Console.WriteLine("M24 second");
        }
    }
    static void M25(int v)
    {
        /*@p25*/if (v == 1)
        {
            Console.WriteLine("M25 first");
        }
        if (v == checked(1))
        {
            Console.WriteLine("M25 second");
        }
    }
    static void M26(int v)
    {
        /*@p26*/if (v == 1)
        {
            Console.WriteLine("M26 first");
        }
        if (v == (int)1)
        {
            Console.WriteLine("M26 second");
        }
    }
    static void M27(int v)
    {
        /*@p27*/if (v == 1)
        {
            Console.WriteLine("M27 first");
        }
        if (v == (short)1)
        {
            Console.WriteLine("M27 second");
        }
    }
    static void M28(int v)
    {
        /*@p28*/if (v == 1)
        {
            Console.WriteLine("M28 first");
        }
        if (v == 1e0)
        {
            Console.WriteLine("M28 second");
        }
    }
    static void M29(int v)
    {
        /*@p29*/if (v == 0)
        {
            Console.WriteLine("M29 first");
        }
        if (v == sizeof(int)-4)
        {
            Console.WriteLine("M29 second");
        }
    }
    static void M30(int v)
    {
        /*@p30*/if (v == 4)
        {
            Console.WriteLine("M30 first");
        }
        if (v == sizeof(int))
        {
            Console.WriteLine("M30 second");
        }
    }
    static void Main()
    {
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M0(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M1(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M2(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M3(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M4(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M5(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M6(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M7(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M8(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M9(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M10(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M11(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M12(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M13(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M14(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M15(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M16(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M17(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M18(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M19(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M20(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M21(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M22(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M23(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M24(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M25(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M26(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M27(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M28(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M29(x);
        foreach (var x in new int[] { 0, 1, 2, 10, 65, -1, 16777217, 16777216, 2147483647, -2147483648, 4 }) M30(x);
    }
}
