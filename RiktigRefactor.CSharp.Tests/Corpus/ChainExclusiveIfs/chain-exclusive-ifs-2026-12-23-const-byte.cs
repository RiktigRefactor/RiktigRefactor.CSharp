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
using System;
class P
{
    static void M0(byte v)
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
    static void M1(byte v)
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
    static void M2(byte v)
    {
        /*@p2*/if (v == 255)
        {
            Console.WriteLine("M2 first");
        }
        if (v == -1)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(byte v)
    {
        /*@p3*/if (v == 255)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 0xFF)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(byte v)
    {
        /*@p4*/if (v == 0)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 256)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(byte v)
    {
        /*@p5*/if (v == 65)
        {
            Console.WriteLine("M5 first");
        }
        if (v == 'A')
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(byte v)
    {
        /*@p6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
        }
        if (v == 1u)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(byte v)
    {
        /*@p7*/if (v == 255)
        {
            Console.WriteLine("M7 first");
        }
        if (v == 255UL)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(byte v)
    {
        /*@p8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
        }
        if (v == (byte)1)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(byte v)
    {
        /*@p9*/if (v == 0)
        {
            Console.WriteLine("M9 first");
        }
        if (v == default)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(byte v)
    {
        /*@p10*/if (v == 255)
        {
            Console.WriteLine("M10 first");
        }
        if (v == 255f)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void Main()
    {
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M0(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M1(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M2(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M3(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M4(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M5(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M6(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M7(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M8(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M9(x);
        foreach (var x in new byte[] { 0, 1, 255, 65 }) M10(x);
    }
}
