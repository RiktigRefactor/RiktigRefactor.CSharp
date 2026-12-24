// ATTACK a y,x,rest
// ATTACK b s,x,rest
using System;
class P
{
    static int n;
    static int N() => ++n;
    static string /*@a*/M(int x, int y, params int[] rest) => x + "-" + y + "-" + string.Join(",", rest);
    static string /*@b*/Q(int x, string s = "d", params int[] rest) => x + "-" + s + "-" + string.Join(",", rest);
    static void Main()
    {
        Console.WriteLine(M(1, 2, 3, 4));
        Console.WriteLine(M(N(), N(), N(), N()));
        Console.WriteLine(M(1, 2));
        Console.WriteLine(M(N(), 2, new[] { N() }));
        Console.WriteLine(Q(1));
        Console.WriteLine(Q(1, "a", 5, 6));
        Console.WriteLine(Q(N(), rest: new[] { N() }));
        Console.WriteLine(Q(rest: new[] { N() }, x: N()));
    }
}
