// ATTACK 1 T --widen-accessibility
// ATTACK 2 T --widen-accessibility
// ATTACK 3 T --widen-accessibility
// ATTACK 4 Ns.T2 --widen-accessibility
// ATTACK 5 T --widen-accessibility
// ATTACK 6 T --widen-accessibility
// ATTACK 7 T --widen-accessibility
using System;
class Base { protected static string Prot() => "Base.Prot"; public static string X() => "Base.X"; protected string Inst() => "Base.Inst"; }
class S : Base {
    private new static string X() => "S.X(private-new)";
    public static string /*@1*/UseX() => X();
    public static string /*@2*/UseProt() => Prot();
    public static string /*@3*/UseInst(S s) => s.Inst();
    private static string /*@4*/PrivMoved() => "priv-moved";
    public static string CallPriv() => PrivMoved();
    private protected static string PP() => "pp";
    public static string /*@5*/UsePP() => PP();
    private static string Fn(Func<int> f) => "Fn(Func<int>)"; public static string Fn(Func<long> f) => "Fn(Func<long>)";
    public static string /*@6*/UseFn() => Fn(() => 1);
    private const int Kp = 3;
    public static int /*@7*/UseK(int x = Kp) => x + Kp;
}
class D : S { public static string Go() => X(); }
static class T { }
namespace Ns { static class T2 { } }
static class Program { static void Main() {
    Console.WriteLine(S.UseX() + S.UseProt() + S.UseInst(new S()) + S.CallPriv() + S.UsePP() + S.UseFn() + S.UseK());
    Console.WriteLine(S.X() + D.Go() + S.Fn(() => 1)); } }
