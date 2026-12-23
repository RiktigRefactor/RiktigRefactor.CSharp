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
// ATTACK p11 -
// ATTACK p12 -
// ATTACK p13 -
// ATTACK p14 -
// ATTACK p15 -
// ATTACK p16 -
// ATTACK p17 -
// ATTACK p18 -
// ATTACK p19 -
// ATTACK p20 -
// ATTACK p21 -
// ATTACK p22 -
// ATTACK p23 -
// ATTACK p24 -
// ATTACK p25 -
// ATTACK p26 -
// ATTACK p27 -
// ATTACK p28 -
// ATTACK p29 -
// ATTACK p30 -
// ATTACK p31 -
// ATTACK p32 -
using System;
class P
{
    static void M0(string? v)
    {
        /*@p0*/if (v == "a")
        {
            Console.WriteLine("M0 first");
        }
        if (v == "a")
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(string? v)
    {
        /*@p1*/if (v == "a")
        {
            Console.WriteLine("M1 first");
        }
        if (v == "\u0061")
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(string? v)
    {
        /*@p2*/if (v == "a")
        {
            Console.WriteLine("M2 first");
        }
        if (v == "\x61")
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(string? v)
    {
        /*@p3*/if (v == "a")
        {
            Console.WriteLine("M3 first");
        }
        if (v == @"a")
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(string? v)
    {
        /*@p4*/if (v == "a")
        {
            Console.WriteLine("M4 first");
        }
        if (v == """a""")
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(string? v)
    {
        /*@p5*/if (v == "a")
        {
            Console.WriteLine("M5 first");
        }
        if (v == $"a")
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(string? v)
    {
        /*@p6*/if (v == "a")
        {
            Console.WriteLine("M6 first");
        }
        if (v == "A")
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(string? v)
    {
        /*@p7*/if (v == null)
        {
            Console.WriteLine("M7 first");
        }
        if (v == default)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(string? v)
    {
        /*@p8*/if (v == null)
        {
            Console.WriteLine("M8 first");
        }
        if (v == null)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(string? v)
    {
        /*@p9*/if (v == "")
        {
            Console.WriteLine("M9 first");
        }
        if (v == default)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(string? v)
    {
        /*@p10*/if (v == "")
        {
            Console.WriteLine("M10 first");
        }
        if (v == null)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(string? v)
    {
        /*@p11*/if (v == "")
        {
            Console.WriteLine("M11 first");
        }
        if (v == string.Empty)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(string? v)
    {
        /*@p12*/if (v == "")
        {
            Console.WriteLine("M12 first");
        }
        if (v == @"")
        {
            Console.WriteLine("M12 second");
        }
    }
    static void M13(string? v)
    {
        /*@p13*/if (v == "a")
        {
            Console.WriteLine("M13 first");
        }
        if (v == "a" + "")
        {
            Console.WriteLine("M13 second");
        }
    }
    static void M14(string? v)
    {
        /*@p14*/if (v == "ab")
        {
            Console.WriteLine("M14 first");
        }
        if (v == "a" + "b")
        {
            Console.WriteLine("M14 second");
        }
    }
    static void M15(string? v)
    {
        /*@p15*/if (v == "v")
        {
            Console.WriteLine("M15 first");
        }
        if (v == nameof(v))
        {
            Console.WriteLine("M15 second");
        }
    }
    static void M16(string? v)
    {
        /*@p16*/if (v == null)
        {
            Console.WriteLine("M16 first");
        }
        if (v == (string?)null)
        {
            Console.WriteLine("M16 second");
        }
    }
    static void M17(string? v)
    {
        /*@p17*/if (v == null)
        {
            Console.WriteLine("M17 first");
        }
        if (v == null!)
        {
            Console.WriteLine("M17 second");
        }
    }
    static void M18(string? v)
    {
        /*@p18*/if (v == "a")
        {
            Console.WriteLine("M18 first");
        }
        if (v == "a"!)
        {
            Console.WriteLine("M18 second");
        }
    }
    static void M19(string? v)
    {
        /*@p19*/if (v == "\n")
        {
            Console.WriteLine("M19 first");
        }
        if (v == @"
")
        {
            Console.WriteLine("M19 second");
        }
    }
    static void M20(string? v)
    {
        /*@p20*/if (v == "a\0")
        {
            Console.WriteLine("M20 first");
        }
        if (v == "a")
        {
            Console.WriteLine("M20 second");
        }
    }
    static void M21(string? v)
    {
        /*@p21*/if (v == "\U00000061")
        {
            Console.WriteLine("M21 first");
        }
        if (v == "a")
        {
            Console.WriteLine("M21 second");
        }
    }
    static void M22(string? v)
    {
        /*@p22*/if (v == "{")
        {
            Console.WriteLine("M22 first");
        }
        if (v == $"{{")
        {
            Console.WriteLine("M22 second");
        }
    }
    static void M23(string? v)
    {
        /*@p23*/if (v == "\\")
        {
            Console.WriteLine("M23 first");
        }
        if (v == @"\")
        {
            Console.WriteLine("M23 second");
        }
    }
    static void M24(string? v)
    {
        /*@p24*/if (v == "\"")
        {
            Console.WriteLine("M24 first");
        }
        if (v == @"""")
        {
            Console.WriteLine("M24 second");
        }
    }
    static void M25(string? v)
    {
        /*@p25*/if (v == "a")
        {
            Console.WriteLine("M25 first");
        }
        if (v == $@"a")
        {
            Console.WriteLine("M25 second");
        }
    }
    static void M26(string? v)
    {
        /*@p26*/if (v == "a")
        {
            Console.WriteLine("M26 first");
        }
        if (v == $"""a""")
        {
            Console.WriteLine("M26 second");
        }
    }
    static void M27(string? v)
    {
        /*@p27*/if (v == "a\nb")
        {
            Console.WriteLine("M27 first");
        }
        if (v == """
            a
            b
            """)
        {
            Console.WriteLine("M27 second");
        }
    }
    static void M28(string? v)
    {
        /*@p28*/if (v == null)
        {
            Console.WriteLine("M28 first");
        }
        if (v == default(string))
        {
            Console.WriteLine("M28 second");
        }
    }
    static void M29(string? v)
    {
        /*@p29*/if (v == "é")
        {
            Console.WriteLine("M29 first");
        }
        if (v == "e\u0301")
        {
            Console.WriteLine("M29 second");
        }
    }
    static void M30(string? v)
    {
        /*@p30*/if (v == "a")
        {
            Console.WriteLine("M30 first");
        }
        if (v == (string)"a")
        {
            Console.WriteLine("M30 second");
        }
    }
    static void M31(string? v)
    {
        /*@p31*/if (v == "a")
        {
            Console.WriteLine("M31 first");
        }
        if (v == ("a"))
        {
            Console.WriteLine("M31 second");
        }
    }
    static void M32(string? v)
    {
        /*@p32*/if (v == "1")
        {
            Console.WriteLine("M32 first");
        }
        if (v == $"{1}")
        {
            Console.WriteLine("M32 second");
        }
    }
    static void Main()
    {
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M0(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M1(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M2(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M3(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M4(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M5(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M6(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M7(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M8(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M9(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M10(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M11(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M12(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M13(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M14(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M15(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M16(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M17(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M18(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M19(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M20(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M21(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M22(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M23(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M24(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M25(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M26(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M27(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M28(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M29(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M30(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M31(x);
        foreach (var x in new string?[] { "a", "A", "", null, "ab", "\n", "a\0", "{", "\\", "\"", "a\nb", "é", "1", "v" }) M32(x);
    }
}
