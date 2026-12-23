// ATTACK c0 -
// ATTACK c1 -
// ATTACK c2 -
// ATTACK c3 -
// ATTACK c4 -
// ATTACK c5 -
// ATTACK c6 -
// ATTACK c7 -
// ATTACK c8 -
// ATTACK c9 -
using System;
class P
{
    static void M0(bool v)
    {
        /*@c0*/if (v)
        {
            Console.WriteLine("M0 first");
        }
        if (!v)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(bool v)
    {
        /*@c1*/if (v == true)
        {
            Console.WriteLine("M1 first");
        }
        if (!v)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(bool v)
    {
        /*@c2*/if (v)
        {
            Console.WriteLine("M2 first");
        }
        if (v == false)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(bool v)
    {
        /*@c3*/if (!v)
        {
            Console.WriteLine("M3 first");
        }
        if (v)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(bool v)
    {
        /*@c4*/if (v == true)
        {
            Console.WriteLine("M4 first");
        }
        if (v == false)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(bool v)
    {
        /*@c5*/if (v != false)
        {
            Console.WriteLine("M5 first");
        }
        if (v != true)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(bool v)
    {
        /*@c6*/if (v is true)
        {
            Console.WriteLine("M6 first");
        }
        if (v is false)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(bool v)
    {
        /*@c7*/if (true == v)
        {
            Console.WriteLine("M7 first");
        }
        if (false == v)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(bool v)
    {
        /*@c8*/if (v & true)
        {
            Console.WriteLine("M8 first");
        }
        if (v == false)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(bool v)
    {
        /*@c9*/if (v == true == true)
        {
            Console.WriteLine("M9 first");
        }
        if (v == false)
        {
            Console.WriteLine("M9 second");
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
        foreach (var x in new bool[] { true, false }) M8(x);
        foreach (var x in new bool[] { true, false }) M9(x);
    }
}
