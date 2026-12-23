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
    static void M0(int? v)
    {
        /*@c0*/if (v.Value == 1)
        {
            Console.WriteLine("M0 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(int? v)
    {
        /*@c1*/if (v.GetValueOrDefault() == 0)
        {
            Console.WriteLine("M1 first");
        }
        if (v == null)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(int? v)
    {
        /*@c2*/if (v == null)
        {
            Console.WriteLine("M2 first");
        }
        if (v.GetValueOrDefault() == 0)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(int? v)
    {
        /*@c3*/if (v.HasValue == false)
        {
            Console.WriteLine("M3 first");
        }
        if (v == null)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(int? v)
    {
        /*@c4*/if (v!.Value == 1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(int? v)
    {
        /*@c5*/if ((v ?? 0) == 0)
        {
            Console.WriteLine("M5 first");
        }
        if (v == null)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(int? v)
    {
        /*@c6*/if (v == null)
        {
            Console.WriteLine("M6 first");
        }
        if (v is null)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(int? v)
    {
        /*@c7*/if (v is null)
        {
            Console.WriteLine("M7 first");
        }
        if (v == 0)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(int? v)
    {
        /*@c8*/if (v! == 1)
        {
            Console.WriteLine("M8 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(int? v)
    {
        /*@c9*/if ((int)v! == 1)
        {
            Console.WriteLine("M9 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void Main()
    {
        foreach (var x in new int?[] { 0, 2, null }) M0(x);
        foreach (var x in new int?[] { 0, 2, null }) M1(x);
        foreach (var x in new int?[] { 0, 2, null }) M2(x);
        foreach (var x in new int?[] { 0, 2, null }) M3(x);
        foreach (var x in new int?[] { 0, 2, null }) M4(x);
        foreach (var x in new int?[] { 0, 2, null }) M5(x);
        foreach (var x in new int?[] { 0, 2, null }) M6(x);
        foreach (var x in new int?[] { 0, 2, null }) M7(x);
        foreach (var x in new int?[] { 0, 2, null }) M8(x);
        foreach (var x in new int?[] { 0, 2, null }) M9(x);
    }
}
