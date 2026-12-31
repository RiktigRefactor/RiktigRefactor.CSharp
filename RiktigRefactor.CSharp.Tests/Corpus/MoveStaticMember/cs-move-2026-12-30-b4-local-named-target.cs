// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
class W { public int F() => 9; public int X = 8; }
class P
{
    public static int /*@a*/F() => 1;
    public static int /*@b*/X = 2;
    public const int /*@c*/K = 3;
    public static int /*@d*/V { get; set; } = 4;
    static void Main()
    {
        var Q = new W(); Console.WriteLine($"{F()} {X} {K,5} {V:x}"); Console.WriteLine($"{(Q == null ? F() : X):d3}"); 
        X++; V += 2; (X, V) = (V, X); Console.WriteLine(X + V * -(X) - (K));
        Console.WriteLine(X is K ? "k" : "n"); switch (X) { case K: break; case > K: Console.WriteLine("gt"); break; }
        var t = (X, V, K); Console.WriteLine(t.X + t.V + t.K); var a = new { X, V, K }; Console.WriteLine(a);
        ref int r = ref X; r = 7; Console.WriteLine(X); int.TryParse("12", out X); Console.WriteLine(X); Console.WriteLine(nameof(X) + nameof(F) + nameof(P.K));
    }
}
class Q { }
