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
class P
{
    static void M0(bool? v)
    {
        /*@p0*/if (v == true)
        {
            Console.WriteLine("M0 first");
        }
        if (v == true)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(bool? v)
    {
        /*@p1*/if (v == true)
        {
            Console.WriteLine("M1 first");
        }
        if (v == false)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(bool? v)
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
    static void M3(bool? v)
    {
        /*@p3*/if (v == false)
        {
            Console.WriteLine("M3 first");
        }
        if (v == default)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(bool? v)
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
    static void M5(bool? v)
    {
        /*@p5*/if (v == null)
        {
            Console.WriteLine("M5 first");
        }
        if (v == (bool?)null)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(bool? v)
    {
        /*@p6*/if (v == false)
        {
            Console.WriteLine("M6 first");
        }
        if (v == default(bool))
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(bool? v)
    {
        /*@p7*/if (v == null)
        {
            Console.WriteLine("M7 first");
        }
        if (v == default(bool?))
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(bool? v)
    {
        /*@p8*/if (v == true)
        {
            Console.WriteLine("M8 first");
        }
        if (v == null)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(bool? v)
    {
        /*@p9*/if (v == null)
        {
            Console.WriteLine("M9 first");
        }
        if (v == null!)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void Main()
    {
        foreach (var x in new bool?[] { true, false, null }) M0(x);
        foreach (var x in new bool?[] { true, false, null }) M1(x);
        foreach (var x in new bool?[] { true, false, null }) M2(x);
        foreach (var x in new bool?[] { true, false, null }) M3(x);
        foreach (var x in new bool?[] { true, false, null }) M4(x);
        foreach (var x in new bool?[] { true, false, null }) M5(x);
        foreach (var x in new bool?[] { true, false, null }) M6(x);
        foreach (var x in new bool?[] { true, false, null }) M7(x);
        foreach (var x in new bool?[] { true, false, null }) M8(x);
        foreach (var x in new bool?[] { true, false, null }) M9(x);
    }
}
