// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
// ATTACK i Q
// ATTACK j Q
// ATTACK k Q
// ATTACK l Q
// ATTACK m Q
// ATTACK n Q
// ATTACK o Q
// ATTACK p Q
// ATTACK q Q
// ATTACK r Q
// ATTACK s Q
// ATTACK t Q
// ATTACK u Q
// ATTACK v Q
// ATTACK w Q
// ATTACK x Q
// ATTACK y Q
// ATTACK z Q
// ATTACK aa Q
// ATTACK ab Q
// ATTACK ac Q
// ATTACK ad Q
// ATTACK ae Q
// ATTACK af Q
// ATTACK ag Q
// ATTACK ah Q
// ATTACK ai Q
// ATTACK aj Q
// ATTACK ak Q
// ATTACK al Q
// ATTACK am Q
// ATTACK an Q
using /*@a*/System;
using /*@b*/Al = /*@c*/P;
using static /*@d*/P;
namespace /*@e*/NS { class /*@f*/Inside { } }
enum Color { /*@g*/Red }
delegate int /*@h*/Del(int /*@i*/x);
interface IFace { static abstract int /*@j*/SA(); static virtual int /*@k*/SV() => 1; static int /*@l*/SN() => 2; int /*@m*/Inst(); }
record /*@n*/Rec(int /*@o*/Pos) { public static int /*@p*/RS(int x) => x; }
/// <summary><see cref="P./*@q*/Twice"/></summary>
class P
{
    /*@r*/static P() { }
    /*@s*/public /*@t*/static /*@u*/int Twice(int /*@v*/x) => 2 * /*@w*/x;
    public static P operator /*@x*/+(P a, P b) => a;
    public static implicit operator /*@y*/int(P p) => 1;
    public int /*@z*/this[int i] => i;
    ~/*@aa*/P() { }
    public /*@ab*/P() { }
    public static int Prop { /*@ac*/get => 1; }
    public static event Action Ev { /*@ad*/add { } remove { } }
    public static int Loc() { int /*@ae*/local = 1; int /*@af*/LF(int y) => y; var f = (int /*@ag*/q) => q; /*@ah*/lbl: var t = (/*@ai*/a: 1, b: 2); var an = new { /*@aj*/Z = 1 }; return LF(local) + f(1) + t.a + an./*@ak*/Z; }
    public static string S() => "P./*@al*/Twice" + nameof(/*@am*/Twice) + $"{/*@an*/Twice(1)}";
}
class Q { }
class Prog { static void Main() { Console.WriteLine(P.Twice(1) + P.S() + P.Loc() + Twice(3) + Al.Twice(4) + Rec.RS(1)); } }
