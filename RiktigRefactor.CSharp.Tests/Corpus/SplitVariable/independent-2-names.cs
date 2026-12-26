// ATTACK a y
// ATTACK b _
// ATTACK c second
// ATTACK d second
// ATTACK e T
// ATTACK f nameof
using System;
class P
{
    static int second = 10;
    static void TryGet(out int v) { v = 99; }
    static void A()
    {
        int y = 10;
        Func<int> f = () => { int x = 1; Console.WriteLine(x); /*@a*/x = 2; Console.WriteLine(x); return y; };
        Console.WriteLine(f());
    }
    static void B()
    {
        int x = 1; Console.WriteLine(x);
        /*@b*/x = 2;
        TryGet(out _);
        Console.WriteLine(x);
    }
    static void C()
    {
        int x = 1; Console.WriteLine(x);
        /*@c*/x = 2;
        Console.WriteLine(x);
        x = 3;
        Console.WriteLine(x);
        second = 5;
        Show();
    }
    static void Show() => Console.WriteLine(second);
    static void D()
    {
        int x = 1; Console.WriteLine(x);
        /*@d*/x = 2;
        Console.WriteLine(x);
        int L() => second;
        Console.WriteLine(L());
    }
    static void E<T>() where T : new()
    {
        int x = 1; Console.WriteLine(x);
        /*@e*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(typeof(T).Name + new T());
    }
    static void F()
    {
        Func<object, string> x = o => "one"; Console.WriteLine(x(1));
        /*@f*/x = o => "two";
        Console.WriteLine(x(1));
        Console.WriteLine(nameof(F));
    }
    static void Main() { A(); B(); C(); D(); E<int>(); F(); }
}
