// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Collections.Generic;
static class X
{
    public static TaskAwaiter GetAwaiter(this in int x) { Unsafe.AsRef(in x) = 2; return Task.CompletedTask.GetAwaiter(); }
}
class P
{
    static async Task M0(int v)
    {
        /*@a*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            await v;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void M1(int v)
    {
        async void L() { v = 2; await Task.CompletedTask; }
        /*@b*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            L();
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(int v)
    {
        IEnumerable<int> It() { v = 2; yield return 1; }
        /*@c*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            foreach (var x in It()) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(int v)
    {
        Func<int, int> f = (int x = 3) => v = x;
        /*@d*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            f(2);
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(int v)
    {
        var fs = new Action[] { () => v = 2 };
        /*@e*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            fs[0]();
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void Main()
    {
        M0(1).Wait(); M0(2).Wait(); M1(1); M2(1); M3(1); M4(1);
    }
}
