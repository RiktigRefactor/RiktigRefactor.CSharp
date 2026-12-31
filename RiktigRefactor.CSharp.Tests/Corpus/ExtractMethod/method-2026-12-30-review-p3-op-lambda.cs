// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static void Main()
    {
        var p = new P(1);
        Func<P> f = static () => new P() + 1; _ = p + 1;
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
static unsafe class E {
  extension(P) {
    public static P operator +(in P a, int b) { fixed (int* x = &a.F) Keeper.saved = x; return a; }
    public static P operator -(in P a) { fixed (int* x = &a.F) Keeper.saved = x; return a; }
    public static bool operator ==(in P a, int b) { fixed (int* x = &a.F) Keeper.saved = x; return true; }
    public static bool operator !=(in P a, int b) => false;
    public static P operator &(in P a, in P b) { fixed (int* x = &a.F) Keeper.saved = x; return a; }
    public static bool operator true(in P p) { Keeper.Keep(in p.F); return false; }
    public static bool operator false(in P p) { Keeper.Keep(in p.F); return false; }
  }
}
