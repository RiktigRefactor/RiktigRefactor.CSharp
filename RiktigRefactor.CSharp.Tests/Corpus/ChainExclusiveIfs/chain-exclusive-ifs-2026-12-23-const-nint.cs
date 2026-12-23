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
using System;
class P
{
    static void M0(int? v)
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
    static void M1(int? v)
    {
        /*@p1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
        }
        if (v == null)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(int? v)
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
    static void M3(int? v)
    {
        /*@p3*/if (v == 0)
        {
            Console.WriteLine("M3 first");
        }
        if (v == default)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(int? v)
    {
        /*@p4*/if (v == null)
        {
            Console.WriteLine("M4 first");
        }
        if (v == null)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(int? v)
    {
        /*@p5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
        }
        if (v == 1L)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(int? v)
    {
        /*@p6*/if (v == 0)
        {
            Console.WriteLine("M6 first");
        }
        if (v == default(int))
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(int? v)
    {
        /*@p7*/if (v == null)
        {
            Console.WriteLine("M7 first");
        }
        if (v == default(int?))
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(int? v)
    {
        /*@p8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
        }
        if (v == (int?)1)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(int? v)
    {
        /*@p9*/if (v == 65)
        {
            Console.WriteLine("M9 first");
        }
        if (v == 'A')
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(int? v)
    {
        /*@p10*/if (v == 1)
        {
            Console.WriteLine("M10 first");
        }
        if (v == 1u)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(int? v)
    {
        /*@p11*/if (v == null)
        {
            Console.WriteLine("M11 first");
        }
        if (v == (int?)null)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(int? v)
    {
        /*@p12*/if (v == 16777217)
        {
            Console.WriteLine("M12 first");
        }
        if (v == 16777216f)
        {
            Console.WriteLine("M12 second");
        }
    }
    static void M13(int? v)
    {
        /*@p13*/if (v == 0)
        {
            Console.WriteLine("M13 first");
        }
        if (v == -0)
        {
            Console.WriteLine("M13 second");
        }
    }
    static void Main()
    {
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M0(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M1(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M2(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M3(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M4(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M5(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M6(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M7(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M8(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M9(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M10(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M11(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M12(x);
        foreach (var x in new int?[] { 0, 1, null, 65, 16777217 }) M13(x);
    }
}
