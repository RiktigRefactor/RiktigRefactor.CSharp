// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
class Program
{
    static unsafe void Main()
    {
        P p; switch (new D()) { case (var v, 0): p = v; break; default: return; }
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(p.F);
        /*]a*/
    }
}
static unsafe class Keeper
{
    public static int* saved;
    public static void Poke() => *saved = 99;
    public static void Init(out P p) { p = new P(1); fixed (int* a = &p.F) saved = a; }
    public static void Init2(out P p, out int q) { p = new P(1); q = 0; fixed (int* a = &p.F) saved = a; }
}
record struct P(int X) { public int F; }
unsafe class D { public void Deconstruct(out P p, out int q) { Keeper.Init2(out p, out q); } public virtual void V(out P p) => Keeper.Init(out p); }
delegate void Out(out P p);
class C { public C(out P p) => Keeper.Init(out p); }
class B { public B(int x) { } }
