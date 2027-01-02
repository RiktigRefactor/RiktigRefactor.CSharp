// ATTACK a -
using System;
class Program
{
    static int Read(P p)
    {
        ref int r = ref p!.F;
        Keeper.Store(ref r);
        Keeper.Poke();
        return p.F;
    }
    static void Main()
    {
        var p = new P(1);
        var result = /*@a*/Read(p);
        Console.WriteLine(result + " " + p.F);
    }
}
static unsafe class Keeper
{
    static int* saved;
    public static void Store(ref int x) { fixed (int* a = &x) saved = a; }
    public static void Poke() => *saved = 99;
}
record struct P(int X) { public int F; }
