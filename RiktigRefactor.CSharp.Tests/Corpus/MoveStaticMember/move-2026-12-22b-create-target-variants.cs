// ATTACK a Z --create-target
// ATTACK b N.Z --create-target
// ATTACK c N.M.Z --create-target
// ATTACK d Console --create-target
// ATTACK e System.Z --create-target
// ATTACK f Other --create-target
// ATTACK g P.Z --create-target
// ATTACK h Ext --create-target
// ATTACK i String --create-target
// ATTACK j Zz --create-target --widen-accessibility
// ATTACK k Func --create-target
// ATTACK l Attribute --create-target
// ATTACK m T --create-target
// ATTACK n var --create-target
// ATTACK o Xattr --create-target
// ATTACK p Helper --create-target
using System;
using N.M;
namespace N { class Existing { } namespace M { class Helper { public static int V() => 100; } } }
[Xattr] class Marked { }
class XattrAttribute : Attribute { }
static class P
{
    public static int /*@a*/A(int x) => x + 1;
    public static int /*@b*/B(int x) => x + 2;
    public static int /*@c*/C(int x) => x + 3;
    public static int /*@d*/D(int x) => x + 4;
    public static int /*@e*/E(int x) => x + 5;
    public static int /*@f*/F(int x) => x + 6;
    public static int /*@g*/G(int x) => x + 7;
    public static int /*@h*/H(this int x) => x + 8;
    public static int /*@i*/I(int x) => x + 9;
    static int /*@j*/J(int x) => x + 10 + secret;
    static int secret = 1;
    public static int /*@k*/K(int x) => x + 11;
    public static int /*@l*/L(int x) => x + 12;
    public static int /*@m*/M<T>(T x) => 13;
    public static int /*@n*/N(int x) => x + 14;
    public static int /*@o*/O(int x) => x + 15;
    public static int /*@p*/Pp(int x) => x + 16;
    public static int Use() => J(1);
}
class Prog
{
    static void Main()
    {
        Func<int, int> f = P.K; var v = 1; String s = "s";
        Console.WriteLine(P.A(1) + P.B(1) + P.C(1) + P.D(1) + P.E(1) + P.F(1) + P.G(1) + 1.H() + P.I(1) + P.Use() + f(1) + P.L(1) + P.M(1) + P.N(v) + P.O(1) + P.Pp(1) + Helper.V() + s + Attribute.GetCustomAttributes(typeof(Marked)).Length);
    }
}
static class Px { }
//// FILE Other.cs
// not a type, just a file
//// FILE Zz.cs
