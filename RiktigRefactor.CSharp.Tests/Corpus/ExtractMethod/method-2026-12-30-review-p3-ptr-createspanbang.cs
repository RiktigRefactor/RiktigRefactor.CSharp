// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static unsafe void Main()
    {
        var p = new P(1);
        fixed (int* x = MemoryMarshal.CreateSpan(ref p!.F, 1)) Keeper.saved = x;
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
delegate void Act(in int x);
unsafe class D { public void M(ref int x) { fixed (int* a = &x) Keeper.saved = a; } }
