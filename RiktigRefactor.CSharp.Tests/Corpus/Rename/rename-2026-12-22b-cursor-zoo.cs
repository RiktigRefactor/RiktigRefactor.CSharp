// ATTACK a Zz
// ATTACK b Zz
// ATTACK c Zz
// ATTACK d Zz
// ATTACK e Zz
// ATTACK f Zz
// ATTACK g Zz
// ATTACK h Zz
// ATTACK i Zz
// ATTACK j Zz
// ATTACK k Zz
// ATTACK l Zz
// ATTACK m Zz
// ATTACK n Zz
// ATTACK o Zz
// ATTACK p Zz
// ATTACK q Zz
// ATTACK r Zz
// ATTACK s Zz
// ATTACK t Zz
// ATTACK u Zz
// ATTACK v Zz
// ATTACK w Zz
// ATTACK x Zz
// ATTACK y Zz
// ATTACK z Zz
// ATTACK a1 Zz
// ATTACK a2 Zz
// ATTACK a3 Zz
// ATTACK a4 Zz
// ATTACK a5 Zz
// ATTACK a6 Zz
// ATTACK a7 Zz
// ATTACK a8 Zz
// ATTACK a9 Zz
using /*@a*/System;
using /*@b*/Txt = System.Text;
using static System./*@c*/Math;
namespace /*@d*/Outer./*@e*/Inner
{
    /// <summary>See <see cref="/*@f*/C{T}"/> and <paramref name="x"/>.</summary>
    [/*@g*/Obsolete("o")]
    class C</*@h*/T> : /*@i*/IDisposable where T : /*@j*/new()
    {
        public /*@k*/C() { }
        /*@l*/~C() { }
        public static C<T> /*@m*/operator +(C<T> a, C<T> b) => a;
        public static /*@n*/implicit operator int(C<T> a) => 1;
        public int /*@o*/this[int /*@p*/i] => i;
        public void /*@q*/Dispose() { }
        public /*@r*/int F(int x) { /*@s*/lbl: if (x > 100) goto /*@t*/lbl; return /*@u*/Abs(x); }
        public (int /*@v*/a, int b) Tup() => (/*@w*/a: 1, b: 2);
        public int G() { /*@x*/var q = /*@y*/this; return /*@z*/base.GetHashCode() * 0 + 1; }
        public event /*@a1*/Action? Ev { /*@a2*/add { } remove { } }
        public int Pr { /*@a3*/get; /*@a4*/init; }
        public string H() => /*@a5*/nameof(H) + /*@a6*/typeof(int).Name + /*@a7*/default(int) + "/*@a8*/H";
        // comment /*@a9*/H here
    }
}
class P
{
    static void Main()
    {
        var c = new Outer.Inner.C<object>();
        Console.WriteLine(c.F(1) + c.G() + c.Tup().a + c[2] + c.H() + ((c + c) != null) + (int)c + new Txt.StringBuilder("x").ToString());
    }
}
