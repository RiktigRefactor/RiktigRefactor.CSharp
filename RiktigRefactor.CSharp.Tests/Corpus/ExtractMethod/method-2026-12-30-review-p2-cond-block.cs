// ATTACK a Extracted
using System; using System.Runtime.CompilerServices;
class Program
{
    static void Main()
    {
        P? p = new P(1);
        _ = p?.Keep;
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(p.Value.F);
        /*]a*/
    }
}
static unsafe class Keeper
{
    public static int* saved;
    public static void Poke() => *saved = 99;
}
static unsafe class E { extension(in P p) { public int Keep { get { fixed (int* a = &p.F) Keeper.saved = a; return 0; } } } }
record struct P(int X) { public int F; }
