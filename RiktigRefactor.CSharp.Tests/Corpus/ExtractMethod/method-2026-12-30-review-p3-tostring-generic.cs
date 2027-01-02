// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static void Main()
    {
        var p = new P();
        _ = p.ToString();
        /*[a*/
        Keeper.Poke();
        _ = p.GetHashCode();
        Console.WriteLine(p);
        Console.WriteLine(Show(p));
        /*]a*/
    }
    static int Show(P p) => Unsafe.SizeOf<P>() > 0 ? Read(p) : 0;
    static unsafe int Read(P p) => *Keeper.saved == 99 ? 1 : 0;
}
static unsafe class Keeper
{
    public static int* saved;
    public static void Poke() => *saved = 99;
    public static void Keep(in int x) { fixed (int* a = &x) saved = a; }
}
unsafe struct L { public int V; public override string ToString() { fixed (int* a = &V) Keeper.saved = a; return ""; } public override int GetHashCode() { fixed (int* a = &V) Keeper.saved = a; return 0; } public override bool Equals(object? o) => true; }
record struct P { public W<L> A; } record struct W<T> { public T V; }
