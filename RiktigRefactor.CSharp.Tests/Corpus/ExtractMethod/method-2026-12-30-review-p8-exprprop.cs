// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
class Program
{
    static unsafe void Main()
    {
        var p = new P();
        _ = p.Y;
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
}
record struct P { public int F; public unsafe int Y => Keep(ref F); static unsafe int Keep(ref int x) { fixed (int* a = &x) Keeper.saved = a; return 0; } }
