// ATTACK a Q
// ATTACK b Q --allow-delegate-identity-changes
// ATTACK c Q --allow-delegate-identity-changes
// ATTACK d Q --allow-delegate-identity-changes
// ATTACK e Q --allow-delegate-identity-changes
// ATTACK f Q --allow-delegate-identity-changes
// ATTACK g Q
// ATTACK h Q --allow-delegate-identity-changes
// ATTACK i Q --allow-delegate-identity-changes
using System;
static class Fn { public static int One() => 1; }
class P<T>
{
    public static Func<int> /*@a*/A() => () => 1;
    public static Func<int> /*@b*/B() => () => 1;
    public static Func<int> /*@c*/C() => static () => 2;
    public static Func<int> /*@d*/D() { int L() => 3; return L; }
    public static Func<int> /*@e*/E() => Fn.One;
    public static Func<int> /*@f*/F => () => 4;
    public static int /*@g*/G(int x) => 2 * x;
    public static Func<int> /*@h*/H() { static int L() => 3; return L; }
    public static Func<int> /*@i*/I(int k) => () => k;
}
class Outer<T>
{
    public class P2 { }
}
class Q { }
class Prog
{
    static void Main()
    {
        Console.WriteLine(P<int>.A() == P<string>.A());
        Console.WriteLine(P<int>.B() == P<string>.B());
        Console.WriteLine(P<int>.C() == P<string>.C());
        Console.WriteLine(P<int>.D() == P<string>.D());
        Console.WriteLine(P<int>.E() == P<string>.E());
        Console.WriteLine(P<int>.F == P<string>.F);
        Console.WriteLine(P<int>.G(1) + P<string>.G(2));
        Console.WriteLine(P<int>.H().Equals(P<string>.H()));
        Console.WriteLine(P<int>.I(1).Method == P<string>.I(1).Method);
    }
}
