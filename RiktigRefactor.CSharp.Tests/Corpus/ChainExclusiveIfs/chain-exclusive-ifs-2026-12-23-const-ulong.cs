// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
// ATTACK p4 -
// ATTACK p5 -
// ATTACK p6 -
// ATTACK p7 -
// ATTACK p8 -
using System;
class P
{
    static void M0(ulong v)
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
    static void M1(ulong v)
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
    static void M2(ulong v)
    {
        /*@p2*/if (v == 18446744073709551615)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 0xFFFFFFFFFFFFFFFF)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(ulong v)
    {
        /*@p3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 1UL)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(ulong v)
    {
        /*@p4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 1u)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(ulong v)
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
    static void M6(ulong v)
    {
        /*@p6*/if (v == 18446744073709551615)
        {
            Console.WriteLine("M6 first");
        }
        if (v == 18446744073709551615f)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(ulong v)
    {
        /*@p7*/if (v == 9007199254740993)
        {
            Console.WriteLine("M7 first");
        }
        if (v == 9007199254740992.0)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(ulong v)
    {
        /*@p8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
        }
        if (v == 1lu)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void Main()
    {
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M0(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M1(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M2(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M3(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M4(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M5(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M6(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M7(x);
        foreach (var x in new ulong[] { 0, 1, 18446744073709551615, 65, 9007199254740993 }) M8(x);
    }
}
