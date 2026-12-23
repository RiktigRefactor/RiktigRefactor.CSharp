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
// ATTACK l -
// ATTACK m -
// ATTACK n -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class P
{
    static int fld;
    static void Touch() { fld++; }
    static void M0(object o)
    {
        if (o is int v)
        {
            /*@a*/if (v == 1) {
            Console.WriteLine("M0 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        }
    }
    static void M1()
    {
        foreach (var v in new[] { 1, 2 })
        {
            /*@b*/if (v == 1) {
            Console.WriteLine("M1 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        }
    }
    static void M2()
    {
        const int v = 1;
        /*@c*/if (v == 1) {
            Console.WriteLine("M2 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3()
    {
        if (!int.TryParse("1", out var v)) return;
        /*@d*/if (v == 1) {
            Console.WriteLine("M3 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4()
    {
        var (v, w) = (1, 2);
        /*@e*/if (v == 1) {
            Console.WriteLine("M4 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
    }
    static IEnumerable<int> M5(int v)
    {
        /*@f*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            yield return 1;
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
            yield return 2;
        }
    }
    static async Task M6(int v)
    {
        /*@g*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            await Task.Yield();
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7()
    {
        Action<int> f = v =>
        {
            /*@h*/if (v == 1) {
            Console.WriteLine("M7 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        };
        f(1); f(2);
    }
    static void M8(int v)
    {
        Action f = () =>
        {
            /*@i*/if (v == 1) {
            Console.WriteLine("M8 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        };
        f();
    }
    static void M9(int v)
    {
        void L()
        {
            /*@j*/if (v == 1) {
            Console.WriteLine("M9 first");
            Chg();
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        }
        void Chg() { }
        L();
    }
    static void M10(int @v)
    {
        /*@k*/if (\u0076 == 1)
        {
            Console.WriteLine("M10 first");
        }
        if (@v == 2)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11(int v, int w)
    {
        /*@l*/if (v == 1)
        {
            Console.WriteLine("M11 first");
        }
        if (w == 2)
        {
            Console.WriteLine("M11 second");
        }
    }
    static void M12(int v)
    {
        switch (v)
        {
            case 1:
            case 2:
                /*@m*/if (v == 1) {
            Console.WriteLine("M12 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
                break;
        }
    }
    static void M13(int v)
    {
        try { throw new Exception(); }
        catch (Exception) when (v > 0)
        {
            /*@n*/if (v == 1) {
            Console.WriteLine("M13 first");
            Touch();
        }
        if (v == 2)
        {
            Console.WriteLine("M13 second");
        }
        }
    }
    static void Main()
    {
        M0(1); M0(2); M1(); M2(); M3(); M4(); foreach (var x in M5(1)) { } foreach (var x in M5(2)) { } M6(1).Wait(); M6(2).Wait(); M7(); M8(1); M8(2); M9(1); M10(1); M10(2); M11(1, 2); M12(1); M12(2); M13(1); M13(2);
    }
}
