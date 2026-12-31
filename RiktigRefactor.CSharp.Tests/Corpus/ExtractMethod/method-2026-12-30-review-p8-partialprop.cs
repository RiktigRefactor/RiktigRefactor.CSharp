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
partial record struct P { public int F; public unsafe partial int Y { get; set; } } partial record struct P { public unsafe partial int Y { get { fixed (int* a = &F) Keeper.saved = a; return 0; } set { } } }
