// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
// ATTACK h second
using System;
using System.Collections.Generic;
class P
{
    static void A()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            try
            {
                if (i == 1) throw new Exception();
                /*@a*/x = i + 10;
                Console.WriteLine(x);
            }
            catch { Console.WriteLine("c" + x); }
        }
    }
    static void B()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            if (i == 2) continue;
            /*@b*/x = i + 10;
            Console.WriteLine(x);
        }
        Console.WriteLine(x);
    }
    static void C()
    {
        int x = 0;
        int i = 0;
        do
        {
            /*@c*/x = i + 10;
            Console.WriteLine(x);
            i++;
        } while (x < 12);
    }
    static void D()
    {
        int x = 0;
        for (int i = 0; i < 3; i++, Console.WriteLine(x))
        {
            /*@d*/x = i + 10;
            Console.WriteLine(x);
        }
    }
    static IEnumerable<int> E()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            try
            {
                /*@e*/x = i + 10;
                yield return x;
            }
            finally { Console.WriteLine("f" + x); }
        }
    }
    static void F()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            switch (i)
            {
                case 0:
                    /*@f*/x = 10;
                    Console.WriteLine(x);
                    break;
                case 1:
                    Console.WriteLine(x);
                    break;
                default:
                    x = 5;
                    break;
            }
        }
    }
    static void G()
    {
        int x = 0;
        int n = 0;
    top:
        if (n == 1) goto read;
        /*@g*/x = 5 + n;
    read:
        Console.WriteLine(x);
        n++;
        if (n < 3) goto top;
    }
    static void H()
    {
        int x = 0;
        foreach (var i in new[] { 1, 2, 3 })
        {
            Console.WriteLine(i == 1 ? -1 : x);
            /*@h*/x = i + 10;
            Console.WriteLine(x);
        }
    }
    static void Main() { A(); B(); C(); D(); foreach (var v in E()) { Console.WriteLine(v); if (v == 11) break; } F(); G(); H(); }
}
