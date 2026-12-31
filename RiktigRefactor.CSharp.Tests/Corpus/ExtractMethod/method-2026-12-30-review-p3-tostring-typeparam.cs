// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static void Main()
    {
        var p = new P<L>();
        _ = p.ToString();
        /*[a*/
        Keeper.Poke();
        _ = p.GetHashCode();
        Console.WriteLine(p);
        Console.WriteLine(Show(p));
        /*]a*/
    }
    static int Show(P<L> p) => Unsafe.SizeOf<P<L>>() > 0 ? Read(p) : 0;
    static unsafe int Read(P<L> p) => *Keeper.saved == 99 ? 1 : 0;
}
static unsafe class Keeper
{
    public static int* saved;
    public static void Poke() => *saved = 99;
    public static void Keep(in int x) { fixed (int* a = &x) saved = a; }
}
unsafe struct L { public int V; public override string ToString() { fixed (int* a = &V) Keeper.saved = a; return ""; } public override int GetHashCode() { fixed (int* a = &V) Keeper.saved = a; return 0; } public override bool Equals(object? o) => true; }
record struct P<T>(T A);
