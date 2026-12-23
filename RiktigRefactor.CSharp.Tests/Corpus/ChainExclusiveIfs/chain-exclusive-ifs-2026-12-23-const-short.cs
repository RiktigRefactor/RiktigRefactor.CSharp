// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
// ATTACK p4 -
// ATTACK p5 -
using System;
class P
{
    static void M0(short v)
    {
        /*@p0*/if (v == -1)
        {
            Console.WriteLine("M0 first");
        }
        if (v == 65535)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(short v)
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
    static void M2(short v)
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
    static void M3(short v)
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
    static void M4(short v)
    {
        /*@p4*/if (v == -1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == '\uffff')
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(short v)
    {
        /*@p5*/if (v == -32768)
        {
            Console.WriteLine("M5 first");
        }
        if (v == 32768)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void Main()
    {
        foreach (var x in new short[] { 0, 1, -1, 65, -32768 }) M0(x);
        foreach (var x in new short[] { 0, 1, -1, 65, -32768 }) M1(x);
        foreach (var x in new short[] { 0, 1, -1, 65, -32768 }) M2(x);
        foreach (var x in new short[] { 0, 1, -1, 65, -32768 }) M3(x);
        foreach (var x in new short[] { 0, 1, -1, 65, -32768 }) M4(x);
        foreach (var x in new short[] { 0, 1, -1, 65, -32768 }) M5(x);
    }
}
