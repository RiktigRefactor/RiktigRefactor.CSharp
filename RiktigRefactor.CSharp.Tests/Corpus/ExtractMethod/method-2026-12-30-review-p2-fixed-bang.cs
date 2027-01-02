// ATTACK a Extracted
using System; using System.Runtime.CompilerServices;
class Program
{
    static unsafe void Main()
    {
        var p = new P(1);
        fixed (int* a = p!) Keeper.saved = a;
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
static unsafe class E { public static ref int GetPinnableReference(this ref P p) => ref p.F; }
record struct P(int X) { public int F; }
