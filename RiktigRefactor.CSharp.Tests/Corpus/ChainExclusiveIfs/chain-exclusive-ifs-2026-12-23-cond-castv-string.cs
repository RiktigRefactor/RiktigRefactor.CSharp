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
// ATTACK c10 -
// ATTACK c11 -
// ATTACK c12 -
using System;
class P
{
    static void M0(string? v)
    {
        /*@c0*/if (v! == "a")
        {
            Console.WriteLine("M0 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(string? v)
    {
        /*@c1*/if ((v) == "a")
        {
            Console.WriteLine("M1 first");
        }
        if (v == null)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(string? v)
    {
        /*@c2*/if (v == "a")
        {
            Console.WriteLine("M2 first");
        }
        if (v?.Length == 1)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(string? v)
    {
        /*@c3*/if ((object?)v == "a")
        {
            Console.WriteLine("M3 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(string? v)
    {
        /*@c4*/if (v is "a")
        {
            Console.WriteLine("M4 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(string? v)
    {
        /*@c5*/if (v == "a")
        {
            Console.WriteLine("M5 first");
        }
        if (v.Equals("b"))
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(string? v)
    {
        /*@c6*/if (string.Equals(v, "a"))
        {
            Console.WriteLine("M6 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(string? v)
    {
        /*@c7*/if (v is null)
        {
            Console.WriteLine("M7 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(string? v)
    {
        /*@c8*/if (v == "a")
        {
            Console.WriteLine("M8 first");
        }
        if (v is not null)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(string? v)
    {
        /*@c9*/if (v as string == "a")
        {
            Console.WriteLine("M9 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(string? v)
    {
        /*@c10*/if (v?.ToString() == "a")
        {
            Console.WriteLine("M10 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(string? v)
    {
        /*@c11*/if (v + "" == "a")
        {
            Console.WriteLine("M11 first");
        }
        if (v == "a")
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(string? v)
    {
        /*@c12*/if (v![..] == "a")
        {
            Console.WriteLine("M12 first");
        }
        if (v == "a")
        {
            Console.WriteLine("M12 second");
        }
    }
    static void Main()
    {
        foreach (var x in new string?[] { "a", "b", "c" }) M0(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M1(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M2(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M3(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M4(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M5(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M6(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M7(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M8(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M9(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M10(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M11(x);
        foreach (var x in new string?[] { "a", "b", "c" }) M12(x);
    }
}
