// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
class P
{
    [Conditional("NEVER_DEFINED_SYMBOL")]
    static void Trace(int v) { }
    static void A()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            if (i > 0) Console.WriteLine(x);
            x = 100;
            Console.WriteLine(x);
            /*@a*/x = i + 10;
            Console.WriteLine(x);
            Trace(x = 0);
        }
    }
    static void B()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            try
            {
                try
                {
                    Console.WriteLine(x);
                    if (i == 1) throw new Exception();
                }
                finally
                {
                    /*@b*/x = i + 10;
                    Console.WriteLine(x);
                }
            }
            catch { }
        }
    }
    static async Task C()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            await Task.Yield();
            /*@c*/x = i + 10;
            await Task.Yield();
            Console.WriteLine(x);
        }
        await Task.Yield();
    }
    static void D()
    {
        int x = 0;
        var o = new object();
        for (int i = 0; i < 3; i++)
        {
            lock (o)
            {
                /*@d*/x = i + 10;
                Console.WriteLine(x);
                if (i == 1) break;
            }
            x = 0;
        }
        Console.WriteLine(x);
    }
    static void E()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            while (true)
            {
                /*@e*/x = i + 10;
                Console.WriteLine(x);
                if (i < 5) break;
                x = 3;
            }
            Console.WriteLine(i);
        }
        x = 7;
        Console.WriteLine(x);
    }
    static void F()
    {
        int x = 0;
        for (int i = 0; i < 3; i++)
        {
            try
            {
                /*@f*/x = i + 10;
                Console.WriteLine(x);
                if (i == 1) continue;
                x = 0;
            }
            finally { Console.WriteLine("fin"); }
            Console.WriteLine(x);
        }
    }
    static void G()
    {
        int x = 0;
        for (int i = 0; i < 4; i++)
        {
            try
            {
                if (i % 2 == 1) throw new Exception();
                /*@g*/x = i + 10;
                Console.WriteLine(x);
                x = -1;
            }
            catch (Exception) when (x > 100) { }
            catch (Exception) { x = -2; }
        }
    }
    static void Main() { A(); B(); C().Wait(); D(); E(); F(); G(); }
}
