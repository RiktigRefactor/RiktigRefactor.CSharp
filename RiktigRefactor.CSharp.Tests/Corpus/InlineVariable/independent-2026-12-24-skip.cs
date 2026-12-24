// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
class P
{
    static int sf = 1;
    static bool flag = false;
    static int[] arr = { 1, 2, 3 };
    static int Bump() => ++sf;
    static int A()
    {
        var /*@a*/v = Bump();
        if (flag)
        {
            return v;
        }
        return 0;
    }
    static int B()
    {
        int r = 0;
        var /*@b*/v = Bump();
        for (int i = 0; i < 3; i++)
        {
            r += v;
        }
        return r;
    }
    static int C()
    {
        int r = 0;
        var /*@c*/v = Bump();
        foreach (var q in arr)
        {
            r += v;
        }
        return r;
    }
    static int D()
    {
        int r = 0, i = 0;
        var /*@d*/v = Bump();
        while (i++ < 3)
        {
            r += v;
        }
        return r;
    }
    static int E()
    {
        var /*@e*/v = Bump();
        switch (sf)
        {
            case 100:
                return v;
        }
        return 0;
    }
    static int F()
    {
        var /*@f*/v = Bump();
        try
        {
            throw new Exception();
        }
        catch
        {
            return 0;
        }
        finally
        {
            Console.WriteLine(v);
        }
    }
    static int G()
    {
        int r = 0, i = 0;
        var /*@g*/v = Bump();
        do
        {
            r += v;
        }
        while (i++ < 2);
        return r;
    }
    static void Main()
    {
        Console.WriteLine(A() + " " + sf);
        Console.WriteLine(B() + " " + sf);
        Console.WriteLine(C() + " " + sf);
        Console.WriteLine(D() + " " + sf);
        Console.WriteLine(E() + " " + sf);
        Console.WriteLine(F() + " " + sf);
        Console.WriteLine(G() + " " + sf);
    }
}
