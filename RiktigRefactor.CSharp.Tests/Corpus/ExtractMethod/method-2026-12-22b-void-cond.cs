// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
using System;
class C { public T Get<T>(T t) { Console.WriteLine("Get " + t); return t; } public void V() => Console.WriteLine("V"); public int this[Index i] { get { Console.WriteLine("idx"); return 1; } } public int Count => 3; }
class P
{
    static void G<T>(C? c, T t) { /*[a*/c?.Get(t)/*]a*/; }
    static void Main()
    {
        C? c = new C(); C? n = null;
        /*[b*/c?.V()/*]b*/;
        /*[c*/n?.V()/*]c*/;
        G(c, 5); G(n, "s");
        var o = new C();
        Console.WriteLine(o[/*[d*/^1/*]d*/]);
        int[] arr = { 1, 2, 3 };
        arr[/*[e*/^1/*]e*/] = 9;
        Console.WriteLine(arr[2]);
    }
}
