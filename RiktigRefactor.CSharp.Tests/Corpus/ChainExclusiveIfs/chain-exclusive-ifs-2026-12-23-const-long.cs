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
using System;
class P
{
    static void M0(long v)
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
    static void M1(long v)
    {
        /*@p1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
        }
        if (v == 1L)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(long v)
    {
        /*@p2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 1u)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(long v)
    {
        /*@p3*/if (v == -1)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 4294967295)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(long v)
    {
        /*@p4*/if (v == -1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 0xFFFFFFFF)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(long v)
    {
        /*@p5*/if (v == 9007199254740993)
        {
            Console.WriteLine("M5 first");
        }
        if (v == 9007199254740992.0)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(long v)
    {
        /*@p6*/if (v == 9223372036854775807)
        {
            Console.WriteLine("M6 first");
        }
        if (v == 9223372036854775807f)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(long v)
    {
        /*@p7*/if (v == -9223372036854775808)
        {
            Console.WriteLine("M7 first");
        }
        if (v == - 9223372036854775808)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(long v)
    {
        /*@p8*/if (v == 65)
        {
            Console.WriteLine("M8 first");
        }
        if (v == 'A')
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(long v)
    {
        /*@p9*/if (v == 4294967296)
        {
            Console.WriteLine("M9 first");
        }
        if (v == 0x100000000)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(long v)
    {
        /*@p10*/if (v == 0)
        {
            Console.WriteLine("M10 first");
        }
        if (v == default)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(long v)
    {
        /*@p11*/if (v == 16777217)
        {
            Console.WriteLine("M11 first");
        }
        if (v == 16777216f)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(long v)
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
    static void Main()
    {
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M0(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M1(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M2(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M3(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M4(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M5(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M6(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M7(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M8(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M9(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M10(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M11(x);
        foreach (var x in new long[] { 0, 1, -1, 4294967295, 9007199254740993, 9007199254740992, 9223372036854775807, -9223372036854775808, 65, 4294967296, 16777217 }) M12(x);
    }
}
