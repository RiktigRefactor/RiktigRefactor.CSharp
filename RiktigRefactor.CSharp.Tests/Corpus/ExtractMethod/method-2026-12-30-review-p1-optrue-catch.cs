// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var p = new P(1);
        try { throw new Exception(); } catch when (p ? true : false) { }
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(p.F);
        /*]a*/
    }
}
static unsafe class Keeper
{
    static int* saved;
    public static void Store(in int x) { fixed (int* a = &x) saved = a; }
    public static void Poke() => *saved = 99;
}
record struct P(int X) { public int F; }
static class E
{
    extension(P)
    {
        public static bool operator true(in P p) { Keeper.Store(in p.F); return true; }
        public static bool operator false(in P p) { Keeper.Store(in p.F); return false; }
    }
}
