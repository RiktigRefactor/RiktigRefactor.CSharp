// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
class Program
{
    static unsafe void Main()
    {
        P p = new();
        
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
record struct P { public int F; public unsafe P() { fixed (int* a = &F) Keeper.saved = a; } }
