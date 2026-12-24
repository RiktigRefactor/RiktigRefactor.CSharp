// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
class P
{
    static int sf = 1;
    static int Bump() => ++sf;
    static int A()
    {
        int r = 0, i = 0;
        var /*@a*/v = Bump();
        L: r += v;
        if (i++ < 2) goto L;
        return r;
    }
    static int B()
    {
        var /*@b*/v = Bump();
        Func<int> f = () => v;
        return f() + f();
    }
    static IEnumerable<int> C()
    {
        var /*@c*/v = Bump();
        yield return v;
    }
    static void Main()
    {
        Console.WriteLine(A() + " " + sf);
        Console.WriteLine(B() + " " + sf);
        var c = C();
        foreach (var x in c) Console.Write(x);
        foreach (var x in c) Console.Write(x);
        Console.WriteLine(" " + sf);
    }
}
