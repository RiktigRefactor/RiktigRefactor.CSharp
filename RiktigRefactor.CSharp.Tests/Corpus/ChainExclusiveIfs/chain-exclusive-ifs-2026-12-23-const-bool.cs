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
    static void M0(bool v)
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
    static void M1(bool v)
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
    static void M2(bool v)
    {
        /*@p2*/if (v == true)
        {
            Console.WriteLine("M2 first");
        }
        if (v == !false)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(bool v)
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
    static void M4(bool v)
    {
        /*@p4*/if (v == true)
        {
            Console.WriteLine("M4 first");
        }
        if (v == (true))
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(bool v)
    {
        /*@p5*/if (v == false)
        {
            Console.WriteLine("M5 first");
        }
        if (v == default(bool))
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(bool v)
    {
        /*@p6*/if (v == true)
        {
            Console.WriteLine("M6 first");
        }
        if (v == true == true)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(bool v)
    {
        /*@p7*/if (v == true)
        {
            Console.WriteLine("M7 first");
        }
        if (v == true || false)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void Main()
    {
        foreach (var x in new bool[] { true, false }) M0(x);
        foreach (var x in new bool[] { true, false }) M1(x);
        foreach (var x in new bool[] { true, false }) M2(x);
        foreach (var x in new bool[] { true, false }) M3(x);
        foreach (var x in new bool[] { true, false }) M4(x);
        foreach (var x in new bool[] { true, false }) M5(x);
        foreach (var x in new bool[] { true, false }) M6(x);
        foreach (var x in new bool[] { true, false }) M7(x);
    }
}
