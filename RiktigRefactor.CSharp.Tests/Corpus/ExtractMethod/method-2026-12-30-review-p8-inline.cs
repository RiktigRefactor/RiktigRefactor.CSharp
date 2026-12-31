// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
class Program
{
    static unsafe void Main()
    {
        var p = new P();
        Span<int> sp = p.A; Keeper.saved = (int*)Unsafe.AsPointer(ref sp[0]); Keeper.saved = &p.F;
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
[InlineArray(1)] struct B { int e; } record struct P { public B A; public int F; }
