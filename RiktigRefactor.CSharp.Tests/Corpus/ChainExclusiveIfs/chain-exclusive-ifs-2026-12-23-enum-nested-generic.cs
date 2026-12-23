// ATTACK p0 -
// ATTACK p1 -
// ATTACK p2 -
// ATTACK p3 -
using System;
class G<T> { public enum E { A, B, A2 = A } }
class P
{
    static void M0(G<int>.E v)
    {
        /*@p0*/if (v == G<int>.E.A)
        {
            Console.WriteLine("M0 first");
        }
        if (v == G<int>.E.B)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(G<int>.E v)
    {
        /*@p1*/if (v == G<int>.E.A)
        {
            Console.WriteLine("M1 first");
        }
        if (v == G<int>.E.A2)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(G<int>.E v)
    {
        /*@p2*/if (v == G<int>.E.A)
        {
            Console.WriteLine("M2 first");
        }
        if (v == G<int>.E.A)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(G<int>.E v)
    {
        /*@p3*/if (v == G<int>.E.B)
        {
            Console.WriteLine("M3 first");
        }
        if (v == G<int>.E.A2)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void Main()
    {
        foreach (var x in new G<int>.E[] { G<int>.E.A, G<int>.E.B }) M0(x);
        foreach (var x in new G<int>.E[] { G<int>.E.A, G<int>.E.B }) M1(x);
        foreach (var x in new G<int>.E[] { G<int>.E.A, G<int>.E.B }) M2(x);
        foreach (var x in new G<int>.E[] { G<int>.E.A, G<int>.E.B }) M3(x);
    }
}
