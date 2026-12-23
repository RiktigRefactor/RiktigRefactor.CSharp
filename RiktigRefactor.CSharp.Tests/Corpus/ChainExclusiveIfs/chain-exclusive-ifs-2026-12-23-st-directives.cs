// ATTACK d0 -
// ATTACK d1 -
// ATTACK d2 -
// ATTACK d3 -
// ATTACK d4 -
// ATTACK d5 -
// ATTACK d6 -
// ATTACK d7 -
// ATTACK d8 -
// ATTACK d9 -
// ATTACK d10 -
// ATTACK d11 -
// ATTACK d12 -
// ATTACK d13 -
// ATTACK d14 -
// ATTACK d15 -
// ATTACK d16 -
// ATTACK d17 -
#define FOO
using System;
#nullable enable
class P
{
    static void A(string s) { Console.WriteLine(s); }
    static void D0(int v)
    {

        /*@d0*/if (v == 1)
        {
            A("D0 first");

        }
#region r
        if (v == 2)
        {
            A("D0 second");
#endregion
        }
    }
    static void D1(int v)
    {

        /*@d1*/if (v == 1)
        {
            A("D1 first");

        }
#pragma warning disable CS0162
        if (v == 2)
        {
            A("D1 second");

        }
    }
    static void D2(int v)
    {

        /*@d2*/if (v == 1)
        {
            A("D2 first");

        }
#if true
        if (v == 2)
        {
            A("D2 second");
#endif
        }
    }
    static void D3(int v)
    {

        /*@d3*/if (v == 1)
        {
            A("D3 first");

        }
#if false
        else { A("E"); }
#endif
        if (v == 2)
        {
            A("D3 second");

        }
    }
    static void D4(int v)
    {

        /*@d4*/if (v == 1)
        {
            A("D4 first");
#if NOPE
            v = 2;
#endif
        }

        if (v == 2)
        {
            A("D4 second");

        }
    }
    static void D5(int v)
    {

        /*@d5*/if (v == 1)
        {
            A("D5 first");

        }

        if (v == 2)
        {
            A("D5 second");
#if !NOPE
            A("in");
#endif
        }
    }
    static void D6(int v)
    {

        /*@d6*/if (v == 1)
        {
            A("D6 first");

        }
#line 500
        if (v == 2)
        {
            A("D6 second");

        }
    }
    static void D7(int v)
    {

        /*@d7*/if (v == 1)
        {
            A("D7 first");

        }
#nullable disable
        if (v == 2)
        {
            A("D7 second");

        }
    }
    static void D8(int v)
    {

        /*@d8*/if (v == 1)
        {
            A("D8 first");
#region x
#endregion
        }

        if (v == 2)
        {
            A("D8 second");

        }
    }
    static void D9(int v)
    {
#if true
        A("pre");
#endif
        /*@d9*/if (v == 1)
        {
            A("D9 first");

        }

        if (v == 2)
        {
            A("D9 second");

        }
    }
    static void D10(int v)
    {

        /*@d10*/if (v == 1)
        {
            A("D10 first");

        }

        if (v == 2)
        {
            A("D10 second");

        }
    }
    static void D11(int v)
    {

        /*@d11*/if (v == 1)
        {
            A("D11 first");

        }
#if DEBUG
        v = 2;
#endif
        if (v == 2)
        {
            A("D11 second");

        }
    }
    static void D12(int v)
    {

        /*@d12*/if (v == 1)
        {
            A("D12 first");

        }
#if !DEBUG
        v = 2;
#endif
        if (v == 2)
        {
            A("D12 second");

        }
    }
    static void D13(int v)
    {

        /*@d13*/if (v == 1)
        {
            A("D13 first");
#if DEBUG
            v = 2;
#endif
        }

        if (v == 2)
        {
            A("D13 second");

        }
    }
    static void D14(int v)
    {

        /*@d14*/if (v == 1)
        {
            A("D14 first");

        }
#line hidden
        if (v == 2)
        {
            A("D14 second");

        }
    }
    static void D15(int v)
    {

        /*@d15*/if (v == 1)
        {
            A("D15 first");

        }
#pragma checksum "x.cs" "{406EA660-64CF-4C82-B6F0-42D48172A799}" "ab"
        if (v == 2)
        {
            A("D15 second");

        }
    }
    static void D16(int v)
    {

        /*@d16*/if (v == 1)
        {
            A("D16 first");
#pragma warning disable
            v.ToString();
#pragma warning restore
        }

        if (v == 2)
        {
            A("D16 second");

        }
    }
    static void D17(int v)
    {

        /*@d17*/if (v == 1)
        {
            A("D17 first");

        }
#warning hello
        if (v == 2)
        {
            A("D17 second");

        }
    }
#if FOO
    static void Other() { }
#endif
    static void Main()
    {
        for (var i = 0; i < 3; i++) D0(i);
        for (var i = 0; i < 3; i++) D1(i);
        for (var i = 0; i < 3; i++) D2(i);
        for (var i = 0; i < 3; i++) D3(i);
        for (var i = 0; i < 3; i++) D4(i);
        for (var i = 0; i < 3; i++) D5(i);
        for (var i = 0; i < 3; i++) D6(i);
        for (var i = 0; i < 3; i++) D7(i);
        for (var i = 0; i < 3; i++) D8(i);
        for (var i = 0; i < 3; i++) D9(i);
        for (var i = 0; i < 3; i++) D10(i);
        for (var i = 0; i < 3; i++) D11(i);
        for (var i = 0; i < 3; i++) D12(i);
        for (var i = 0; i < 3; i++) D13(i);
        for (var i = 0; i < 3; i++) D14(i);
        for (var i = 0; i < 3; i++) D15(i);
        for (var i = 0; i < 3; i++) D16(i);
        for (var i = 0; i < 3; i++) D17(i);
    }
}
