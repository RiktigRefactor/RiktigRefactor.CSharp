// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var p = new P(1);
        var q = new P(2);
        ref P r = ref (DateTime.Now.Year > 1 ? ref p! : ref q!);
        Keeper.Store(ref r.F);
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(p.F);
        /*]a*/
    }
}
static unsafe class Keeper
{
    static int* saved;
    public static void Store(ref int x) { fixed (int* a = &x) saved = a; }
    public static void Poke() => *saved = 99;
}
record struct P(int X) { public int F; }
