// ATTACK a Extracted
using System; using System.Runtime.CompilerServices;
class Program
{
    static void Main()
    {
        var p = new P(1);
        (DateTime.Now.Year > 1 ? p : p).Keep();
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
static unsafe class E { public static void Keep(this in P p) { fixed (int* a = &p.F) Keeper.saved = a; } }
record struct P(int X) { public int F; }
