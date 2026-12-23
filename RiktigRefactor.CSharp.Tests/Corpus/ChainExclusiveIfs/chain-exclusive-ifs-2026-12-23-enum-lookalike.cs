// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
enum E { A = 1, B = 2 }
class C { public int A { get { Console.WriteLine("get A"); return 1; } } public int B { get { Console.WriteLine("get B"); return 2; } } public static int S { get { Console.WriteLine("get S"); return 2; } } public const int K = 1; public static readonly int R = 2; }
class Sx { public static int Q = Init(); static int Init() { Console.WriteLine("init Sx"); return 2; } public const int K2 = 2; }
class P
{
    const int LocalK = 1;
    static void M1(int v)
    {
        C E = new C();
        /*@a*/if (v == E.A)
        {
            Console.WriteLine("M1 first");
        }
        if (v == E.B)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(int v)
    {
        /*@b*/if (v == C.K)
        {
            Console.WriteLine("M2 first");
        }
        if (v == C.S)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(int v)
    {
        /*@c*/if (v == LocalK)
        {
            Console.WriteLine("M3 first");
        }
        if (v == C.R)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(int v)
    {
        const int one = 1;
        /*@d*/if (v == one)
        {
            Console.WriteLine("M4 first");
        }
        if (v == Sx.Q)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(int v)
    {
        /*@e*/if (v == 1)
        {
            Console.WriteLine("M5 first");
        }
        if (v == Sx.K2)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(E v)
    {
        const E k = E.A;
        /*@f*/if (v == k)
        {
            Console.WriteLine("M6 first");
        }
        if (v == E.A)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void Main()
    {
        for (var i = 0; i < 3; i++) { M1(i); M2(i); M3(i); M4(i); M5(i); M6((E)i); }
    }
}
