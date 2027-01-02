// ATTACK a Extracted
using System; using System.Runtime.CompilerServices;
class Program
{
    static void Main()
    {
        var t = (new P(1), 1);
        var u = ((C, int))t;
        /*[a*/
        Keeper.Poke();
        Console.WriteLine(t.Item1.F);
        /*]a*/
    }
}
static unsafe class Keeper
{
    public static int* saved;
    public static void Poke() => *saved = 99;
}
class C { public static unsafe explicit operator C(in P p) { fixed (int* a = &p.F) Keeper.saved = a; return new C(); } }
record struct P(int X) { public int F; }
