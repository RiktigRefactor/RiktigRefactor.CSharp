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
    static void M0(uint v)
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
    static void M1(uint v)
    {
        /*@p1*/if (v == 4294967295)
        {
            Console.WriteLine("M1 first");
        }
        if (v == -1)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(uint v)
    {
        /*@p2*/if (v == 4294967295)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 0xFFFFFFFF)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(uint v)
    {
        /*@p3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 1u)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(uint v)
    {
        /*@p4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 1L)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(uint v)
    {
        /*@p5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
        }
        if (v == -1)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(uint v)
    {
        /*@p6*/if (v == 0)
        {
            Console.WriteLine("M6 first");
        }
        if (v == -0)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(uint v)
    {
        /*@p7*/if (v == 4294967295)
        {
            Console.WriteLine("M7 first");
        }
        if (v == 4294967295u)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(uint v)
    {
        /*@p8*/if (v == 4294967295)
        {
            Console.WriteLine("M8 first");
        }
        if (v == 4294967295L)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(uint v)
    {
        /*@p9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
        }
        if (v == '\u0001')
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(uint v)
    {
        /*@p10*/if (v == 4294967295)
        {
            Console.WriteLine("M10 first");
        }
        if (v == 4294967295f)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(uint v)
    {
        /*@p11*/if (v == 4294967295)
        {
            Console.WriteLine("M11 first");
        }
        if (v == 4294967296f)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(uint v)
    {
        /*@p12*/if (v == 4294967040)
        {
            Console.WriteLine("M12 first");
        }
        if (v == 4294967040f)
        {
            Console.WriteLine("M12 second");
        }
    }
    static void M13(uint v)
    {
        /*@p13*/if (v == 4294967295)
        {
            Console.WriteLine("M13 first");
        }
        if (v == 4294967295.0)
        {
            Console.WriteLine("M13 second");
        }
    }
    static void Main()
    {
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M0(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M1(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M2(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M3(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M4(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M5(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M6(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M7(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M8(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M9(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M10(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M11(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M12(x);
        foreach (var x in new uint[] { 0, 1, 4294967295, 4294967040, 2 }) M13(x);
    }
}
