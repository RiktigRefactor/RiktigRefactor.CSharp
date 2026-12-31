// ATTACK a Extracted
using System; using System.Runtime.CompilerServices;
class Program
{
    static void Log(H h) { }
    static void Main()
    {
        var p = new P(1);
        Log($"{p}");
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
    public H(int l, int c) { }
    public void AppendFormatted(in P p) { fixed (int* a = &p.F) Keeper.saved = a; }
}
record struct P(int X) { public int F; }
