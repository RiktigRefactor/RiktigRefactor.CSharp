// ATTACK a Extracted
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Collections; using System.Collections.Generic; using System.Linq;
class Program
{
    static void Main()
    {
        var p = new P(1);
        var s = p switch { (0, 0) => 1, _ => 2 };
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
  public static IEnumerator<int> GetEnumerator(this in P p) { fixed (int* x = &p.F) Keeper.saved = x; return new List<int>{1}.GetEnumerator(); }
  public static void Deconstruct(this in P p, out int a, out int b) { fixed (int* x = &p.F) Keeper.saved = x; a = b = 0; }
  public static TaskAwaiter GetAwaiter(this in P p) { fixed (int* x = &p.F) Keeper.saved = x; return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); }
  public static void Add(this List<int> l, in P p) { fixed (int* x = &p.F) Keeper.saved = x; l.Add(1); }
}
