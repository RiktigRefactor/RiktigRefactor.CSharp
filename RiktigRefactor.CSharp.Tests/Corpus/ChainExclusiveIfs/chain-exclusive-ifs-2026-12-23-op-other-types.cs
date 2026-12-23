// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
using System;
class P
{
    static void M1(object v)
    {
        /*@a*/if (v == "a")
        {
            Console.WriteLine("M1 first");
        }
        if (v == null)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(dynamic v)
    {
        /*@b*/if (v == 1)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(double v)
    {
        /*@c*/if (v == 1)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(decimal v)
    {
        /*@d*/if (v == 1)
        {
            Console.WriteLine("M4 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(nint v)
    {
        /*@e*/if (v == 1)
        {
            Console.WriteLine("M5 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6<T>(T v) where T : class
    {
        /*@f*/if (v == null)
        {
            Console.WriteLine("M6 first");
        }
        if (v == "a")
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(Int128 v)
    {
        /*@g*/if (v == 1)
        {
            Console.WriteLine("M7 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(float v)
    {
        /*@h*/if (v == 16777216)
        {
            Console.WriteLine("M8 first");
        }
        if (v == 16777217)
        {
            Console.WriteLine("M8 second");
        }
    }
    static void M9(nuint v)
    {
        /*@i*/if (v == 1)
        {
            Console.WriteLine("M9 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
    }
    static unsafe void M10(int* v)
    {
        /*@j*/if (v == null)
        {
            Console.WriteLine("M10 first");
        }
        if (v == (int*)1)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(Enum v)
    {
        /*@k*/if (v == null)
        {
            Console.WriteLine("M11 first");
        }
        if (v == (Enum)DayOfWeek.Monday)
        {
            Console.WriteLine("M11 second");
        }
    }
    static unsafe void Main()
    {
        M1("a"); M1(null!); M2(1); M3(1); M4(1); M5(1); M6<string>("a"); M6<string>(null!); M7(1); M8(16777216); M9(1); M10(null); M11(null!);
    }
}
