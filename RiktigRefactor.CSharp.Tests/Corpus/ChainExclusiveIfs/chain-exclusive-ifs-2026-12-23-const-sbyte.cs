// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
// ATTACK p4 -
// ATTACK p5 -
// ATTACK p6 -
// ATTACK p7 -
using System;
class P
{
    static void M0(sbyte v)
    {
        /*@p0*/if (v == -1)
        {
            Console.WriteLine("M0 first");
        }
        if (v == 255)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(sbyte v)
    {
        /*@p1*/if (v == -1)
        {
            Console.WriteLine("M1 first");
        }
        if (v == -1L)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(sbyte v)
    {
        /*@p2*/if (v == -1)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 0xFF)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(sbyte v)
    {
        /*@p3*/if (v == 65)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 'A')
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(sbyte v)
    {
        /*@p4*/if (v == -1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == - 1)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(sbyte v)
    {
        /*@p5*/if (v == -128)
        {
            Console.WriteLine("M5 first");
        }
        if (v == 128)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(sbyte v)
    {
        /*@p6*/if (v == -1)
        {
            Console.WriteLine("M6 first");
        }
        if (v == 4294967295)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(sbyte v)
    {
        /*@p7*/if (v == -1)
        {
            Console.WriteLine("M7 first");
        }
        if (v == -1.0)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void Main()
    {
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M0(x);
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M1(x);
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M2(x);
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M3(x);
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M4(x);
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M5(x);
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M6(x);
        foreach (var x in new sbyte[] { 0, 1, -1, 65, -128, 127 }) M7(x);
    }
}
