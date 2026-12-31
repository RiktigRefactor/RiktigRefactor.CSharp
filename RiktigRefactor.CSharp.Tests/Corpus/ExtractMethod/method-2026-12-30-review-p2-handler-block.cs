// ATTACK a Extracted
using System; using System.Runtime.CompilerServices;
class Program
{
    static void Main()
    {
        var p = new P(1);
        p.Log($"x");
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
[InterpolatedStringHandler] unsafe struct H
{
    public H(int l, int c, in P p) { fixed (int* a = &p.F) Keeper.saved = a; }
    public void AppendLiteral(string s) { }
}
static class E { extension(P p) { public void Log([InterpolatedStringHandlerArgument("p")] H h) { } } }
record struct P(int X) { public int F; }
