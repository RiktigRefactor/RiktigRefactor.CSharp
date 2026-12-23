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
using System;
class P
{
    static void M0(char v)
    {
        /*@p0*/if (v == 'A')
        {
            Console.WriteLine("M0 first");
        }
        if (v == 65)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(char v)
    {
        /*@p1*/if (v == 'A')
        {
            Console.WriteLine("M1 first");
        }
        if (v == '\u0041')
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(char v)
    {
        /*@p2*/if (v == 'A')
        {
            Console.WriteLine("M2 first");
        }
        if (v == '\x41')
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(char v)
    {
        /*@p3*/if (v == 'A')
        {
            Console.WriteLine("M3 first");
        }
        if (v == '\x0041')
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(char v)
    {
        /*@p4*/if (v == 'A')
        {
            Console.WriteLine("M4 first");
        }
        if (v == 0x41)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(char v)
    {
        /*@p5*/if (v == 'A')
        {
            Console.WriteLine("M5 first");
        }
        if (v == 65u)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(char v)
    {
        /*@p6*/if (v == 'A')
        {
            Console.WriteLine("M6 first");
        }
        if (v == 65L)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(char v)
    {
        /*@p7*/if (v == 'A')
        {
            Console.WriteLine("M7 first");
        }
        if (v == 65.0)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(char v)
    {
        /*@p8*/if (v == '\0')
        {
            Console.WriteLine("M8 first");
        }
        if (v == 0)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(char v)
    {
        /*@p9*/if (v == '\0')
        {
            Console.WriteLine("M9 first");
        }
        if (v == default)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(char v)
    {
        /*@p10*/if (v == 'a')
        {
            Console.WriteLine("M10 first");
        }
        if (v == 'A')
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(char v)
    {
        /*@p11*/if (v == '\n')
        {
            Console.WriteLine("M11 first");
        }
        if (v == 10)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(char v)
    {
        /*@p12*/if (v == '\n')
        {
            Console.WriteLine("M12 first");
        }
        if (v == '\u000A')
        {
            Console.WriteLine("M12 second");
        }
    }
    static void M13(char v)
    {
        /*@p13*/if (v == 'A')
        {
            Console.WriteLine("M13 first");
        }
        if (v == (char)65)
        {
            Console.WriteLine("M13 second");
        }
    }
    static void M14(char v)
    {
        /*@p14*/if (v == '\'')
        {
            Console.WriteLine("M14 first");
        }
        if (v == 39)
        {
            Console.WriteLine("M14 second");
        }
    }
    static void M15(char v)
    {
        /*@p15*/if (v == '\\')
        {
            Console.WriteLine("M15 first");
        }
        if (v == 92)
        {
            Console.WriteLine("M15 second");
        }
    }
    static void M16(char v)
    {
        /*@p16*/if (v == 'A')
        {
            Console.WriteLine("M16 first");
        }
        if (v == '\u0041')
        {
            Console.WriteLine("M16 second");
        }
    }
    static void M17(char v)
    {
        /*@p17*/if (v == 'A')
        {
            Console.WriteLine("M17 first");
        }
        if (v == 65UL)
        {
            Console.WriteLine("M17 second");
        }
    }
    static void M18(char v)
    {
        /*@p18*/if (v == 'A')
        {
            Console.WriteLine("M18 first");
        }
        if (v == 65f)
        {
            Console.WriteLine("M18 second");
        }
    }
    static void M19(char v)
    {
        /*@p19*/if (v == 'A')
        {
            Console.WriteLine("M19 first");
        }
        if (v == 65m)
        {
            Console.WriteLine("M19 second");
        }
    }
    static void Main()
    {
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M0(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M1(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M2(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M3(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M4(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M5(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M6(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M7(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M8(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M9(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M10(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M11(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M12(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M13(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M14(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M15(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M16(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M17(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M18(x);
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\'', '\\', 'z' }) M19(x);
    }
}
