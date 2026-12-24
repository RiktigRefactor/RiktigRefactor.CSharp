// ATTACK a y,x
using System;
class P
{
    static int n;
    static int N() => ++n;
    static string /*@a*/M((int, int) x, int? y) => x + "-" + y;
    static void Main()
    {
        Console.WriteLine(M((N(), N()), N()));
        Console.WriteLine(M(default, null));
        var t = (1, 2);
        Console.WriteLine(M(t, t.Item1));
        Console.WriteLine(M((t.Item1 = 5, 6), t.Item1));
        int v = 0;
        Console.WriteLine(M((v, v), v = 3));
        Console.WriteLine(M((v, 0), v++));
        Console.WriteLine(M((0, 0), v is var z ? z : 0));
    }
}
