// ATTACK a Q
// ATTACK b Q
// ATTACK c NS.Deep.Q2
// ATTACK d NS.Deep.Q2
// ATTACK e Q
global using static GP;
global using GA = P;
using System;
using static P;
using A = P;
using static NS.Deep.Q2;
static class GP { public static int E(long x) => 1000; }
class P
{
    public static int /*@a*/M(int x) => x + 1;
    public static int /*@b*/K = 5;
    public static int /*@c*/N(int x) => x + 2;
    public const int /*@d*/C = 7;
    public static int /*@e*/E(int x) => 9;
}
class Q { }
namespace NS.Deep { class Q2 { public static int Existing(int x) => 0; } }
namespace NS { class User { public static int Go() => global::P.M(1) + A.M(2) + M(3) + K + A.K + N(1) + C + A.C + GA.M(1) + E(1); } }
class Prog
{
    static void Main()
    {
        int NS = 1; int Q = 2;
        Func<int, int> f = M; Func<int, int> g = A.N;
        Console.WriteLine(M(NS) + K + Q + f(1) + g(1) + nameof(M) + nameof(A.K) + N(4) + C + global::NS.User.Go() + $"{M(1)}{K:X}{(K > 1 ? C : N(1))}" + Other.Go());
    }
}
//// FILE Other.cs
using static P;
class Other { public static int Go() { int Q = 1; return M(Q) + P.M(2) + K + GA.N(1) + C + E(1); } class NS { } }
