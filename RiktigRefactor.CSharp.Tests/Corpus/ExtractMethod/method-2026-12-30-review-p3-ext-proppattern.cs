// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static void Main()
    {
        var p = new P(1);
        _ = p is { Prop: 0 };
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
  extension(ref P p) {
    public void operator +=(int b) { fixed (int* x = &p.F) Keeper.saved = x; }
    public void operator ++() { fixed (int* x = &p.F) Keeper.saved = x; }
    public int Prop { get { fixed (int* x = &p.F) Keeper.saved = x; return 0; } }
    public int this2() { fixed (int* x = &p.F) Keeper.saved = x; return 0; }
  }
}
