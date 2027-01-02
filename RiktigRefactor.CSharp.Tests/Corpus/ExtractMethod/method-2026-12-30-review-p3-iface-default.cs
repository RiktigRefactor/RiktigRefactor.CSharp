// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static unsafe void Keep<T>(T x) where T : struct { }
    static void Main()
    {
        var p = new P(1);
        Keeper.Keep(p.F);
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
    public static void Keep(in int x) { fixed (int* a = &x) saved = a; }
}
record struct P(int X) { public int F; }
interface I { int Get(); void Nop() { } }
