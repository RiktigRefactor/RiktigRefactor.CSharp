// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK e second
// ATTACK f second
// ATTACK g second
// ATTACK h second
// ATTACK i second
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
class D : IDisposable { public int V; public void Dispose() => Console.WriteLine("d" + V); }
class P
{
    static bool Get(out int v) { v = 9; return true; }
    static unsafe void A()
    {
        int x = 1;
        ref int r = ref Unsafe.AsRef<int>(Unsafe.AsPointer(ref x));
        /*@a*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(r);
    }
    static void B()
    {
        int x = 1;
        ref uint r = ref Unsafe.As<int, uint>(ref x);
        /*@b*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(r);
    }
    static unsafe void C()
    {
        int x = 1;
        void* p = Unsafe.AsPointer(ref x);
        /*@c*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(*(int*)p);
    }
    static void E()
    {
        int x = 1;
        Console.WriteLine(x);
        /*@e*/x = 2;
        if (Get(out var y) && y > x) Console.WriteLine(x + y);
        (x, var z) = (5, 6);
        Console.WriteLine(x + z);
    }
    static void F()
    {
        D x = new D { V = 1 };
        using (x)
        {
            /*@f*/x = new D { V = 2 };
            Console.WriteLine(x.V);
        }
    }
    static void G(int k)
    {
        int x = 1;
        switch (k)
        {
            case 0:
                /*@g*/x = 2;
                Console.WriteLine(x);
                goto case 1;
            case 1:
                Console.WriteLine("one");
                break;
        }
    }
    static void H()
    {
        int x = 1;
        try
        {
            Console.WriteLine(x);
        }
        finally
        {
            /*@h*/x = 2;
            Console.WriteLine(x);
        }
        try { /*@i*/x = 3; Console.WriteLine(x); x = 4; } finally { Console.WriteLine("f"); }
        Console.WriteLine(x);
    }
    static void Main() { A(); B(); C(); E(); F(); G(0); H(); }
}
