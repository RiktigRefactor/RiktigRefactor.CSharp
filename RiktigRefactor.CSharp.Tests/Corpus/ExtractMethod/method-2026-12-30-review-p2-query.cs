// ATTACK a Extracted
using System; using System.Runtime.CompilerServices;
class Program
{
    static void Main()
    {
        var p = new P(1);
        var q = from x in p select x;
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
static unsafe class E { public static int Select(this in P p, Func<int,int> f) { fixed (int* a = &p.F) Keeper.saved = a; return 0; } }
record struct P(int X) { public int F; }
