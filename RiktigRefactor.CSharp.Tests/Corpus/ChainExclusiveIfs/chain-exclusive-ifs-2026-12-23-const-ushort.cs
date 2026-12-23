// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
// ATTACK p4 -
using System;
class P
{
    static void M0(ushort v)
    {
        /*@p0*/if (v == 65535)
        {
            Console.WriteLine("M0 first");
        }
        if (v == -1)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(ushort v)
    {
        /*@p1*/if (v == 65535)
        {
            Console.WriteLine("M1 first");
        }
        if (v == '\uffff')
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(ushort v)
    {
        /*@p2*/if (v == 65)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 0x41)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(ushort v)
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
    static void M4(ushort v)
    {
        /*@p4*/if (v == 65)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 65L)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void Main()
    {
        foreach (var x in new ushort[] { 0, 1, 65535, 65 }) M0(x);
        foreach (var x in new ushort[] { 0, 1, 65535, 65 }) M1(x);
        foreach (var x in new ushort[] { 0, 1, 65535, 65 }) M2(x);
        foreach (var x in new ushort[] { 0, 1, 65535, 65 }) M3(x);
        foreach (var x in new ushort[] { 0, 1, 65535, 65 }) M4(x);
    }
}
