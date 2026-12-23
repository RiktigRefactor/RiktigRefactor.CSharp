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
// ATTACK c13 -
// ATTACK c14 -
// ATTACK c15 -
// ATTACK c16 -
// ATTACK c17 -
// ATTACK c18 -
// ATTACK c19 -
// ATTACK c20 -
// ATTACK c21 -
// ATTACK c22 -
// ATTACK c23 -
// ATTACK c24 -
using System;
enum E { Z, A, B }
class P
{
    static void M0(int v)
    {
        /*@c0*/if ((byte)v == 1)
        {
            Console.WriteLine("M0 first");
        }
        if (v == 257)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(int v)
    {
        /*@c1*/if (v == 257)
        {
            Console.WriteLine("M1 first");
        }
        if ((byte)v == 1)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(int v)
    {
        /*@c2*/if ((long)v == 1L)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(int v)
    {
        /*@c3*/if (unchecked((uint)v) == 4294967295)
        {
            Console.WriteLine("M3 first");
        }
        if (v == -1)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(int v)
    {
        /*@c4*/if (+v == 1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(int v)
    {
        /*@c5*/if (-v == -1)
        {
            Console.WriteLine("M5 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(int v)
    {
        /*@c6*/if (v + 0 == 1)
        {
            Console.WriteLine("M6 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(int v)
    {
        /*@c7*/if (checked(v) == 1)
        {
            Console.WriteLine("M7 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(int v)
    {
        /*@c8*/if ((v) == 1)
        {
            Console.WriteLine("M8 first");
        }
        if (((v)) == 2)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(int v)
    {
        /*@c9*/if ((int?)v == 1)
        {
            Console.WriteLine("M9 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
    }
    static void M10(int v)
    {
        /*@c10*/if ((E)v == E.A)
        {
            Console.WriteLine("M10 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(int v)
    {
        /*@c11*/if ((v == 1) is true)
        {
            Console.WriteLine("M11 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(int v)
    {
        /*@c12*/if (default == v)
        {
            Console.WriteLine("M12 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M12 second");
        }
    }
    static void M13(int v)
    {
        /*@c13*/if (v == 1)
        {
            Console.WriteLine("M13 first");
        }
        if (v % 256 == 1)
        {
            Console.WriteLine("M13 second");
        }
    }
    static void M14(int v)
    {
        /*@c14*/if (v.CompareTo(1) == 0)
        {
            Console.WriteLine("M14 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M14 second");
        }
    }
    static void M15(int v)
    {
        /*@c15*/if ((object)v == null)
        {
            Console.WriteLine("M15 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M15 second");
        }
    }
    static void M16(int v)
    {
        /*@c16*/if ((short)v == 1)
        {
            Console.WriteLine("M16 first");
        }
        if (v == 65537)
        {
            Console.WriteLine("M16 second");
        }
    }
    static void M17(int v)
    {
        /*@c17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
        }
        if (v is 2)
        {
            Console.WriteLine("M17 second");
        }
    }
    static void M18(int v)
    {
        /*@c18*/if (v is 1)
        {
            Console.WriteLine("M18 first");
        }
        if (v is 2)
        {
            Console.WriteLine("M18 second");
        }
    }
    static void M19(int v)
    {
        /*@c19*/if (v is 1 or 2)
        {
            Console.WriteLine("M19 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M19 second");
        }
    }
    static void M20(int v)
    {
        /*@c20*/if ((v & 1) == 1)
        {
            Console.WriteLine("M20 first");
        }
        if (v == 3)
        {
            Console.WriteLine("M20 second");
        }
    }
    static void M21(int v)
    {
        /*@c21*/if (v == 1)
        {
            Console.WriteLine("M21 first");
        }
        if (Equals(v, 2))
        {
            Console.WriteLine("M21 second");
        }
    }
    static void M22(int v)
    {
        /*@c22*/if (1.Equals(v))
        {
            Console.WriteLine("M22 first");
        }
        if (v == 1)
        {
            Console.WriteLine("M22 second");
        }
    }
    static void M23(int v)
    {
        /*@c23*/if (v == 1)
        {
            Console.WriteLine("M23 first");
        }
        if ((char)v == 'A')
        {
            Console.WriteLine("M23 second");
        }
    }
    static void M24(int v)
    {
        /*@c24*/if (v == 65)
        {
            Console.WriteLine("M24 first");
        }
        if ((char)v == 'A')
        {
            Console.WriteLine("M24 second");
        }
    }
    static void Main()
    {
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M0(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M1(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M2(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M3(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M4(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M5(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M6(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M7(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M8(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M9(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M10(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M11(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M12(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M13(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M14(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M15(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M16(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M17(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M18(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M19(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M20(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M21(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M22(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M23(x);
        foreach (var x in new int[] { 0, 1, 2, 3, 257, -1, 65, 65537 }) M24(x);
    }
}
