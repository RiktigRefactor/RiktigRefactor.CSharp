// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
class Program
{
    static unsafe void Main()
    {
        var p = new P();
        p.F = 1; Keeper.saved = &p.B[0] - 0; Keeper.saved = &p.F;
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
unsafe struct P { public fixed int B[1]; public int F; }
