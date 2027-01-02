// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var t = (new P(1), 2);
        ref int r = ref t!.Item2;
        Keeper.Store(ref r);
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(t.Item2);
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
