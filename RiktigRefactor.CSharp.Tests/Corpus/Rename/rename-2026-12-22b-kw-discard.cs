// ATTACK a _
// ATTACK b _
// ATTACK c _
// ATTACK d _
// ATTACK e _
using System;
class P
{
    static int /*@e*/fld = 1;
    static void M(out int x) { x = 99; }
    static void Main()
    {
        int /*@a*/tmp = 1;
        M(out _);
        _ = 7;
        Console.WriteLine(tmp);
        Func<int, int, int> f = (/*@b*/p, _) => p;
        Console.WriteLine(f(1, 2));
        Two();
        Three();
        Console.WriteLine(fld);
    }
    static void Two()
    {
        int /*@c*/t2 = 3;
        var (_, b) = (10, 20);
        (_, var c) = (30, 40);
        Console.WriteLine(t2 + b + c);
        M(out _);
        _ = 5;
        if (fld is var _) Console.WriteLine("ok");
    }
    static void Three()
    {
        object o = 4;
        string /*@d*/t3 = "t3";
        if (o is int _) Console.WriteLine(t3);
        Console.WriteLine(o switch { string _ => "s", _ => "other" });
        M(out var _);
        M(out _);
        Console.WriteLine(t3);
    }
}
