// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static unsafe void Main()
    {
        var p = new P(1);
        ref int r = ref E.Field(ref p!);
        fixed (int* x = &r) Keeper.saved = x;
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
    public static void Keep(in int x) { fixed (int* a = &x) saved = a; }
}
record struct P(int X) { public int F; }
static class E { [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "F")] public static extern ref int Field(ref P p); }
